////////////////////////////////////////////////////////////////////////////////////////
// This file is part of the U3 SDK: https://github.com/smartlydressedgames/u3-sdk/    //
// Please refer to the included LICENSE.txt for copyright notice and license details. //
////////////////////////////////////////////////////////////////////////////////////////
using UnityEngine;

namespace SDG.Unturned
{
	public class BlinkingLight : MonoBehaviour
	{
		public GameObject target;

		private float blinkTime;

		/// <summary>
		/// Driven by LightLODManager once per frame instead of a per-component Update.
		/// Konner 2026-07-07: consolidated to avoid the overhead of one native MonoBehaviour
		/// update call per blinking light.
		/// </summary>
		internal void Tick()
		{
			if (target == null)
			{
				return;
			}

			if (Time.time - blinkTime < 1.0f)
			{
				return;
			}
			blinkTime = Time.time;

			target.SetActive(!target.activeSelf);
		}

		private void OnEnable()
		{
			LightLODManager.Register(this);
		}

		private void OnDisable()
		{
			LightLODManager.Unregister(this);
		}
	}
}