using System;
using NUnit.Framework;
using RedCatEngine.CommonServices.Services.UpdatableService;
using UnityEngine.TestTools;

namespace RedCatEngine.UniversalServices.Tests
{
	public class UpdatableServiceTests
	{
		private class ManualUpdateTrigger : IUpdateTrigger
		{
			public event Action UpdateEvent;
			public event Action FixedUpdateEvent;
			public event Action LateUpdateEvent;

			public void Update()
				=> UpdateEvent?.Invoke();
		}

		private class ThrowingUpdatable : IUpdatable
		{
			public void OnUpdate()
				=> throw new InvalidOperationException("Test listener failure");
		}

		private class CountingUpdatable : IUpdatable
		{
			public int Calls { get; private set; }

			public void OnUpdate()
				=> Calls++;
		}

		[Test]
		public void GivenThrowingListener_WhenUpdate_ThenNextListenerStillUpdated()
		{
			LogAssert.ignoreFailingMessages = true;
			var trigger = new ManualUpdateTrigger();
			var service = new UpdatableService(trigger, "Test");
			var counter = new CountingUpdatable();
			service.AddUpdatable(new ThrowingUpdatable());
			service.AddUpdatable(counter);

			Assert.DoesNotThrow(trigger.Update);
			Assert.AreEqual(1, counter.Calls);

			service.Dispose();
		}
	}
}
