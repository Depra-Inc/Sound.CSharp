// SPDX-License-Identifier: Apache-2.0
// © 2024-2026 Depra <n.melnikov@depra.org>

using System;

namespace Depra.Sound
{
	public sealed class AudioChannelHasNoRoutes : Exception
	{
		public AudioChannelHasNoRoutes(AudioChannelId channel) :
			base($"Audio channel '{channel}' has no routes") { }
	}
}
