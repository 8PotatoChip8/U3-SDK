////////////////////////////////////////////////////////////////////////////////////////
// This file is part of the U3 SDK: https://github.com/smartlydressedgames/u3-sdk/    //
// Please refer to the included LICENSE.txt for copyright notice and license details. //
////////////////////////////////////////////////////////////////////////////////////////
using System.Collections.Generic;
using UnityEngine;

namespace SDG.Unturned
{
	/// <summary>
	/// Ticks LightLOD, FlickeringLight, and BlinkingLight components from a single Update rather
	/// than one native Update call per light. Each enabled light still does the same work it used
	/// to do in its own Update, but the per-call overhead of many small MonoBehaviour updates is
	/// avoided in areas with lots of dynamic lights (vehicle headlights, fires, sentries, etc.).
	/// Konner 2026-07-07: based on profiling, the scattered per-light updates were a noticeable
	/// chunk of main-thread time in lit areas.
	/// </summary>
	internal class LightLODManager : MonoBehaviour
	{
		public static LightLODManager Get()
		{
			if (instance == null)
			{
				GameObject gameObject = new GameObject("LightLODManager");
				DontDestroyOnLoad(gameObject);
				gameObject.hideFlags = HideFlags.HideAndDontSave;
				instance = gameObject.AddComponent<LightLODManager>();
			}

			return instance;
		}

#if GAME
		internal static void Register(LightLOD lod)
		{
			if (lod == null)
			{
				return;
			}

			Get().lightLods.Add(lod);
		}

		internal static void Unregister(LightLOD lod)
		{
			if (lod == null || instance == null)
			{
				return;
			}

			instance.lightLods.Remove(lod);
		}
#endif // GAME

		internal static void Register(FlickeringLight flicker)
		{
			if (flicker == null)
			{
				return;
			}

			Get().flickeringLights.Add(flicker);
		}

		internal static void Unregister(FlickeringLight flicker)
		{
			if (flicker == null || instance == null)
			{
				return;
			}

			instance.flickeringLights.Remove(flicker);
		}

		internal static void Register(BlinkingLight blink)
		{
			if (blink == null)
			{
				return;
			}

			Get().blinkingLights.Add(blink);
		}

		internal static void Unregister(BlinkingLight blink)
		{
			if (blink == null || instance == null)
			{
				return;
			}

			instance.blinkingLights.Remove(blink);
		}

		private void Start()
		{
			CommandLogMemoryUsage.OnExecuted += OnLogMemoryUsage;
		}

		private void OnDestroy()
		{
			CommandLogMemoryUsage.OnExecuted -= OnLogMemoryUsage;
		}

		private void OnLogMemoryUsage(List<string> results)
		{
#if GAME
			results.Add($"LightLOD managed lights: {lightLods?.Count ?? 0} flicker: {flickeringLights?.Count ?? 0} blink: {blinkingLights?.Count ?? 0}");
#else
			results.Add($"LightLOD managed lights: 0 flicker: {flickeringLights?.Count ?? 0} blink: {blinkingLights?.Count ?? 0}");
#endif // GAME
		}

		private void Update()
		{
			// Flickering/blinking are deliberate effects, so they keep ticking even when LODs are
			// disabled (cinematic mode / -DisableLightLODs). Only the distance-based light LODs
			// are skipped, matching the previous per-component behaviour.
#if GAME
			tickLightLODs();
#endif // GAME
			tickFlickeringLights();
			tickBlinkingLights();
		}

#if GAME
		private void tickLightLODs()
		{
			if (LightLOD.WantsLightLODsOff || lightLods.Count < 1)
			{
				return;
			}

			for (int index = lightLods.Count - 1; index >= 0; --index)
			{
				LightLOD lod = lightLods[index];
				if (lod == null)
				{
					lightLods.RemoveAtFast(index);
					continue;
				}

				lod.Tick();
			}
		}
#endif // GAME

		private void tickFlickeringLights()
		{
			if (flickeringLights.Count < 1)
			{
				return;
			}

			for (int index = flickeringLights.Count - 1; index >= 0; --index)
			{
				FlickeringLight flicker = flickeringLights[index];
				if (flicker == null)
				{
					flickeringLights.RemoveAtFast(index);
					continue;
				}

				flicker.Tick();
			}
		}

		private void tickBlinkingLights()
		{
			if (blinkingLights.Count < 1)
			{
				return;
			}

			for (int index = blinkingLights.Count - 1; index >= 0; --index)
			{
				BlinkingLight blink = blinkingLights[index];
				if (blink == null)
				{
					blinkingLights.RemoveAtFast(index);
					continue;
				}

				blink.Tick();
			}
		}

#if GAME
		private List<LightLOD> lightLods = new List<LightLOD>();
#endif // GAME
		private List<FlickeringLight> flickeringLights = new List<FlickeringLight>();
		private List<BlinkingLight> blinkingLights = new List<BlinkingLight>();

		private static LightLODManager instance;
	}
}