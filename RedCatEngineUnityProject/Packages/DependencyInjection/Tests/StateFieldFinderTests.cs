using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using RedCatEngine.DependencyInjection.Specials.StateCheck;
using UnityEngine;

namespace RedCatEngine.DependencyInjection.Tests
{
	/// <summary>
	/// Тест на рефлексии: осознанное исключение из правила «тесты не проверяют структуру типов».
	/// Проверяет саму проверку скрытого состояния на модельных типах.
	/// </summary>
	public sealed class StateFieldFinderTests
	{
		private static readonly Type[] Roots = { typeof(ISampleRoot), typeof(ISampleGenericRoot<>) };

		private List<string> _violations;

		[OneTimeSetUp]
		public void FindViolations()
		{
			_violations = new StateFieldFinder().FindStateFields(new[] { typeof(StateFieldFinderTests).Assembly }, Roots);
		}

		[TestCase(nameof(CleanSample))]
		[TestCase(nameof(StaticAndConstSample))]
		[TestCase(nameof(AllowedOnFieldSample))]
		[TestCase(nameof(AllowedOnClassSample))]
		[TestCase(nameof(ClosureHolderSample))]
		public void CleanTypes_HaveNoViolations(string typeName)
		{
			CollectionAssert.IsEmpty(For(typeName));
		}

		[TestCase(nameof(NonSerializedSample), "_cache")]
		[TestCase(nameof(PrivateSample), "_state")]
		[TestCase(nameof(ReadonlySample), "_readonly")]
		[TestCase(nameof(PublicReadonlySample), "Readonly")]
		[TestCase(nameof(EventSample), "Happened")]
		[TestCase(nameof(EmptyReasonSample), "_state")]
		[TestCase(nameof(AutoPropertySample), "Counter")]
		public void StateTypes_ReportField(string typeName, string fieldName)
		{
			CollectionAssert.AreEqual(new[] { $"{FullName(typeName)}.{fieldName}" }, For(typeName));
		}

		[Test]
		public void InheritedField_ReportedOnceAtDeclaringType()
		{
			CollectionAssert.AreEqual(new[] { $"{FullName(nameof(BaseSample))}._baseState" }, For(nameof(BaseSample)));
			CollectionAssert.IsEmpty(For(nameof(ChildSample)));
		}

		[Test]
		public void BaseOutsideRoots_FieldReportedAtBase()
		{
			CollectionAssert.AreEqual(
					new[] { $"{FullName(nameof(PlainBaseSample))}._plainState" },
					For(nameof(PlainBaseSample)));
		}

		[Test]
		public void GenericInterfaceRoot_FindsImplementation()
		{
			CollectionAssert.AreEqual(new[] { $"{FullName(nameof(GenericRootSample))}._state" }, For(nameof(GenericRootSample)));
		}

		[Test]
		public void AbstractAndGenericDefinitions_AreChecked()
		{
			Assert.AreEqual(1, For(nameof(AbstractSample)).Count);
			Assert.AreEqual(1, For(typeof(GenericDefinitionSample<>).Name).Count);
		}

		[Test]
		public void TypeOutsideRoots_IsIgnored()
		{
			CollectionAssert.IsEmpty(For(nameof(NotRootSample)));
		}

		private static string FullName(string typeName)
			=> $"{typeof(StateFieldFinderTests).FullName}+{typeName}";

		private List<string> For(string typeName)
		{
			var prefix = FullName(typeName) + ".";
			return _violations.Where(item => item.StartsWith(prefix, StringComparison.Ordinal)).ToList();
		}

		private interface ISampleRoot
		{
		}

		private interface ISampleGenericRoot<T>
		{
		}

		private sealed class CleanSample : ISampleRoot
		{
			[SerializeField] private int _value;
			[SerializeReference] private object _reference;
			public int PublicValue;
		}

		private sealed class StaticAndConstSample : ISampleRoot
		{
			public const int CONSTANT = 1;
			private static int _counter;
		}

		private sealed class NonSerializedSample : ISampleRoot
		{
			[NonSerialized] public int _cache;
		}

		private sealed class PrivateSample : ISampleRoot
		{
			private int _state;
		}

		private sealed class ReadonlySample : ISampleRoot
		{
			private readonly int _readonly = 1;
		}

		private sealed class PublicReadonlySample : ISampleRoot
		{
			public readonly int Readonly = 1;
		}

		private sealed class EventSample : ISampleRoot
		{
			public event Action Happened;
		}

		private sealed class AutoPropertySample : ISampleRoot
		{
			public int Counter { get; set; }
		}

		private sealed class AllowedOnFieldSample : ISampleRoot
		{
			[AllowState("test")] private int _state;
		}

		[AllowState("test")]
		private sealed class AllowedOnClassSample : ISampleRoot
		{
			private int _state;
			private int _other;
		}

		private sealed class EmptyReasonSample : ISampleRoot
		{
			[AllowState("")] private int _state;
		}

		private abstract class BaseSample : ISampleRoot
		{
			private int _baseState;
		}

		private sealed class ChildSample : BaseSample
		{
			[SerializeField] private int _value;
		}

		private abstract class PlainBaseSample
		{
			private int _plainState;
		}

		private sealed class PlainChildSample : PlainBaseSample, ISampleRoot
		{
		}

		private sealed class GenericRootSample : ISampleGenericRoot<float>
		{
			private float _state;
		}

		private abstract class AbstractSample : ISampleRoot
		{
			private int _state;
		}

		private sealed class GenericDefinitionSample<T> : ISampleRoot
		{
			private T _state;
		}

		private sealed class NotRootSample
		{
			private int _state;
		}

		private sealed class ClosureHolderSample : ISampleRoot
		{
			[SerializeField] private int _value;

			public Func<int> Make()
			{
				var local = _value;
				return () => local;
			}
		}
	}
}
