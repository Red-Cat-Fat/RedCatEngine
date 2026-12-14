using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace RedCatEngine.DependencyInjection.Specials.StateCheck
{
	/// <summary>
	/// Ищет в долгоживущих типах скрытое состояние: поля экземпляра, которые Unity не сериализует.
	/// Ничего не решает и не логирует, только возвращает факты для теста.
	/// </summary>
	public sealed class StateFieldFinder
	{
		private const BindingFlags FIELD_FLAGS
				= BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

		private const string BACKING_FIELD_SUFFIX = ">k__BackingField";

		/// <summary>
		/// Возвращает нарушения вида <c>Тип.поле</c> по классам сборок, приводимым к одному из корней.
		/// Унаследованное поле сообщается один раз, у объявившего типа.
		/// Базовые классы из проверяемых сборок проверяются тоже, даже если сами к корню не приводятся;
		/// базовые классы из прочих сборок (Unity, BCL) пропускаются.
		/// </summary>
		/// <param name="assemblies">Проверяемые сборки.</param>
		/// <param name="rootTypes">Корни: класс, интерфейс или открытый generic-интерфейс (например, IValue&lt;&gt;).</param>
		/// <returns>Отсортированный список без повторов; пустой, если нарушений нет.</returns>
		public List<string> FindStateFields(IEnumerable<Assembly> assemblies, IReadOnlyList<Type> rootTypes)
		{
			var result = new SortedSet<string>(StringComparer.Ordinal);
			var checkedAssemblies = new HashSet<Assembly>(assemblies);

			foreach(var type in checkedAssemblies.SelectMany(assembly => assembly.GetTypes()))
			{
				if(!type.IsClass
				   || type.IsDefined(typeof(CompilerGeneratedAttribute), false)
				   || !rootTypes.Any(root => IsInheritedFrom(type, root)))
					continue;

				for(var owner = type; owner != null && checkedAssemblies.Contains(owner.Assembly); owner = owner.BaseType)
					AddStateFields(owner, result);
			}

			return result.ToList();
		}

		private static void AddStateFields(Type owner, ISet<string> result)
		{
			if(HasReason(owner))
				return;

			foreach(var field in owner.GetFields(FIELD_FLAGS))
			{
				if(IsSerialized(field)
				   || HasReason(field))
					continue;

				result.Add($"{owner.FullName ?? owner.Name}.{GetFieldName(field)}");
			}
		}

		private static bool IsInheritedFrom(Type type, Type root)
		{
			if(!root.IsGenericTypeDefinition)
				return root.IsAssignableFrom(type);

			if(root.IsInterface)
				return type.GetInterfaces().Any(item => item.IsGenericType && item.GetGenericTypeDefinition() == root);

			for(var current = type; current != null; current = current.BaseType)
			{
				if(current.IsGenericType
				   && current.GetGenericTypeDefinition() == root)
					return true;
			}

			return false;
		}

		private static bool IsSerialized(FieldInfo field)
			=> field.IsDefined(typeof(SerializeField), false)
			   || field.IsDefined(typeof(SerializeReference), false)
			   || (field.IsPublic
			       && !field.IsInitOnly
			       && !field.IsDefined(typeof(NonSerializedAttribute), false));

		private static bool HasReason(MemberInfo member)
		{
			var attribute = (AllowStateAttribute)Attribute.GetCustomAttribute(member, typeof(AllowStateAttribute), false);
			return attribute != null && !string.IsNullOrWhiteSpace(attribute.Reason);
		}

		private static string GetFieldName(FieldInfo field)
		{
			var name = field.Name;
			return name.StartsWith("<", StringComparison.Ordinal) && name.EndsWith(BACKING_FIELD_SUFFIX, StringComparison.Ordinal)
					? name.Substring(1, name.Length - 1 - BACKING_FIELD_SUFFIX.Length)
					: name;
		}
	}
}
