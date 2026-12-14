using System.Linq;
using NUnit.Framework;
using RedCatEngine.DependencyInjection.Specials.StateCheck;
using UnityEngine;
using RedCatEngine.Conditions.Base;

namespace RedCatEngine.Conditions.Tests
{
    /// <summary>
    /// Тест на рефлексии: осознанное исключение из правила «тесты не проверяют структуру типов».
    /// Долгоживущий тип (его экземпляр живёт в ScriptableObject или корневом сервисе) не должен хранить
    /// скрытое состояние: оно удерживает ссылки на объекты закрытой сцены.
    /// Законное состояние помечается <see cref="AllowStateAttribute"/> с причиной.
    /// </summary>
    public class ConditionsStateFieldTests
    {
        [Test]
        public void LongLivingTypes_HaveNoHiddenState()
        {
            var assembly = typeof(ICondition).Assembly;

            Assert.IsTrue(
                    assembly.GetTypes().Any(type => type.IsClass && typeof(ICondition).IsAssignableFrom(type)),
                    "В сборке нет типов от корня — проверка ничего не проверяет");

            var violations = new StateFieldFinder().FindStateFields(
                    new[] { assembly },
                    new[] { typeof(ICondition), typeof(ScriptableObject) });

            Assert.IsEmpty(violations, "Скрытое состояние (пометить [AllowState(\"причина\")] или убрать):\n" + string.Join("\n", violations));
        }
    }
}
