using System;

namespace RedCatEngine.DependencyInjection.Specials.StateCheck
{
	/// <summary>
	/// Помечает поле или класс долгоживущего типа (действие, условие, значение, награда, ScriptableObject):
	/// состояние экземпляра здесь законно. Без пометки <see cref="StateFieldFinder"/> считает такое поле нарушением,
	/// потому что скрытое состояние в объекте, живущем дольше сцены, держит ссылки на объекты закрытой сцены.
	/// </summary>
	[AttributeUsage(AttributeTargets.Field | AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
	public sealed class AllowStateAttribute : Attribute
	{
		/// <param name="reason">Почему состояние законно. Пустая причина не принимается.</param>
		public AllowStateAttribute(string reason)
		{
			Reason = reason;
		}

		public string Reason { get; }
	}
}
