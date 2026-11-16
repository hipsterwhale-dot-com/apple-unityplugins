using System;
using Apple.Core;
using Apple.GameController.Controller;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TestTools;

namespace Apple.CoreHaptics.Tests
{
	public class CHHapticGCControllerTests
	{
		private CHHapticEngine _eng;
		
		[OneTimeSetUp]
		public void SetupScene()
		{
			_ = new AppleLogger();
		}

		[OneTimeTearDown]
		public void TearDownScene()
		{
			_eng?.DestroyAllPlayers();
			_eng?.Destroy();
			
			GCControllerService.Shutdown();
		}

		[TearDown]
		public void Teardown()
		{
			_eng?.DestroyAllPlayers();
		}

		private void CreateControllerEngine()
		{
			GCControllerService.Initialize();

			GCController controllerWithHaptics = null;
			foreach (var controller in GCControllerService.GetConnectedControllers())
			{
				if (controller.Handle.HasHaptics)
				{
					controllerWithHaptics = controller;
					break;
				}
			}

			if (controllerWithHaptics == null)
			{
				Assert.Inconclusive("No controller with haptics connected");
			}
			
			_eng = controllerWithHaptics.CreateHapticsEngine();
			
			if (_eng == null)
			{
				Assert.Inconclusive("Could not create engine using GCController. Is APPLE_CORE_HAPTICS not defined?");
			}
		}
		
		[UnityTest]
		public IEnumerator Test_Engine_GCController_Creation()
		{
			if (_eng == null)
			{
				CreateControllerEngine();
			}
			
			yield return new WaitForSeconds(0.1f);

			UnityEngine.Assertions.Assert.IsNotNull(_eng, "Failed to create the CHHapticEngine.");
			Assert.IsTrue(_eng.EnginePtr != IntPtr.Zero, "Creating engine resulted in null object pointer.");
		}

		[UnityTest]
		public IEnumerator Test_Engine_GCController_MakesPlayer_WithEvent()
		{
			if (_eng == null)
			{
				CreateControllerEngine();
			}

			var e = new CHHapticTransientEvent();
			var p = _eng!.MakePlayer(new List<CHHapticEvent> { e });

			yield return new WaitForSeconds(0.1f);

			UnityEngine.Assertions.Assert.IsNotNull(p, "Failed to create a player with an event.");
		}

		[UnityTest]
		public IEnumerator Test_Engine_GCController_MakesPlayer_WithTextAsset()
		{
			if (_eng == null)
			{
				CreateControllerEngine();
			}

			var ahapText = Resources.Load<TextAsset>("Boing");
			UnityEngine.Assertions.Assert.IsNotNull(ahapText, "Failed to load Boing from resources.");
			var ahap = new CHHapticPattern(ahapText);
			UnityEngine.Assertions.Assert.IsNotNull(ahap, "Failed to create a CHHapticPattern from the text asset.");
			var p = _eng!.MakePlayer(ahap);

			yield return new WaitForSeconds(0.1f);

			UnityEngine.Assertions.Assert.IsNotNull(p, "Failed to create a player with a CHHapticPattern built from a TextAsset.");
		}

		[UnityTest]
		public IEnumerator Test_Engine_GCController_MakesPlayer_WithTextAssetContents()
		{
			if (_eng == null)
			{
				CreateControllerEngine();
			}

			var ahapText = Resources.Load<TextAsset>("Boing");
			UnityEngine.Assertions.Assert.IsNotNull(ahapText, "Failed to load Boing from resources.");
			var ahap = new CHHapticPattern(ahapText.text);
			UnityEngine.Assertions.Assert.IsNotNull(ahap, "Failed to create a CHHapticPattern from the text asset.");
			var p = _eng!.MakePlayer(ahap);

			yield return new WaitForSeconds(0.1f);

			UnityEngine.Assertions.Assert.IsNotNull(p, "Failed to create a player with a CHHapticPattern built from a TextAsset.");
		}

		[UnityTest]
		public IEnumerator Test_Engine_GCController_PlayEvent()
		{
			if (_eng == null)
			{
				CreateControllerEngine();
			}

			var e = new List<CHHapticEvent> 
			{
				new CHHapticTransientEvent {
					Time = 0f
				},
				new CHHapticContinuousEvent {
					EventDuration = 1f,
					Time = 0.5f
				},
			};
			var p = _eng!.MakePlayer(e);
			_eng.Start();
			p.Start();

			yield return new WaitForSeconds(0.1f);

			UnityEngine.Assertions.Assert.IsNotNull(p, "Failed to create a player with an event.");
		}
	}
}
