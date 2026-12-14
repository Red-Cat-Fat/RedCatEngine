using System;
using NUnit.Framework;
using RedCatEngine.DependencyInjection.Containers;
using RedCatEngine.DependencyInjection.Containers.Interfaces.Application;
using RedCatEngine.DependencyInjection.Tests.SpecialSubClasses;

namespace RedCatEngine.DependencyInjection.Tests
{
	public sealed class ClosedContainerResolveTests
	{
		[Test]
		public void ClosedContainer_TryGetAndGetSingle_WritesOneErrorPerType()
		{
			var diagnostics = new RecordingContainerDiagnostics();
			var container = new ApplicationContainer(null, diagnostics);
			var service = container.BindAsSingle(new FirstService());
			container.Dispose();

			Assert.IsTrue(container.TryGetSingle<FirstService>(out var found));
			Assert.AreSame(service, found);
			Assert.AreSame(service, container.GetSingle<FirstService>());
			Assert.AreEqual(1, diagnostics.Errors.Count);
			StringAssert.Contains("FirstService", diagnostics.Errors[0]);
			StringAssert.Contains(container.Name, diagnostics.Errors[0]);

			container.TryGetSingle<SecondService>(out _);
			Assert.AreEqual(2, diagnostics.Errors.Count);
		}

		[Test]
		public void AliveContainer_WritesNoErrors()
		{
			var diagnostics = new RecordingContainerDiagnostics();
			var container = new ApplicationContainer(null, diagnostics);
			container.BindAsSingle(new FirstService());

			container.TryGetSingle<FirstService>(out _);
			container.GetSingle<FirstService>();

			Assert.IsEmpty(diagnostics.Errors);
		}

		[Test]
		public void ServiceResolvingInOwnDispose_WritesNoErrors()
		{
			var diagnostics = new RecordingContainerDiagnostics();
			var container = new ApplicationContainer(null, diagnostics);
			container.BindAsSingle(new FirstService());
			var resolver = container.BindAsArray(new ResolvingInDisposeService(container));

			container.Dispose();

			Assert.IsTrue(resolver.WasDisposed);
			Assert.IsTrue(resolver.IsDisposedInsideDispose);
			Assert.IsEmpty(diagnostics.Errors);
		}

		[Test]
		public void ClosedParent_ClosesChild_ErrorFromChildAndParent()
		{
			var diagnostics = new RecordingContainerDiagnostics();
			var parent = new ApplicationContainer(null, diagnostics);
			parent.BindAsSingle(new FirstService());
			var child = parent.CreateChildContainer("Child", null);
			parent.Dispose();

			child.TryGetSingle<FirstService>(out _);

			Assert.AreEqual(2, diagnostics.Errors.Count);
		}

		[Test]
		public void ClosedChild_ResolvesParentAndOwnTypes_ErrorsOnlyFromChild()
		{
			var diagnostics = new RecordingContainerDiagnostics();
			var parent = new ApplicationContainer(null, diagnostics);
			parent.BindAsSingle(new FirstService());
			var child = parent.CreateChildContainer("Child", null);
			child.BindAsSingle(new SecondService());
			child.Dispose();

			child.TryGetSingle<FirstService>(out _);
			child.TryGetSingle<SecondService>(out _);

			Assert.AreEqual(2, diagnostics.Errors.Count);
			foreach(var error in diagnostics.Errors)
				StringAssert.Contains(child.Name, error);
		}

		[Test]
		public void ParentDisposedWithLiveChildService_ChildServiceResolvesParentType_NoErrors()
		{
			var diagnostics = new RecordingContainerDiagnostics();
			var parent = new ApplicationContainer(null, diagnostics);
			parent.BindAsSingle(new FirstService());
			var child = parent.CreateChildContainer("Child", null);
			child.BindAsArray(new ResolvingInDisposeService(child));

			parent.Dispose();
			parent.Dispose();
			child.Dispose();

			Assert.IsEmpty(diagnostics.Errors);
		}

		private sealed class FirstService
		{
		}

		private sealed class SecondService
		{
		}

		private sealed class ResolvingInDisposeService : IDisposable
		{
			private readonly IApplicationContainer _container;

			public ResolvingInDisposeService(IApplicationContainer container)
			{
				_container = container;
			}

			public bool WasDisposed { get; private set; }

			public bool IsDisposedInsideDispose { get; private set; }

			public void Dispose()
			{
				WasDisposed = true;
				IsDisposedInsideDispose = _container.IsDisposed;
				_container.TryGetSingle<FirstService>(out _);
			}
		}
	}
}
