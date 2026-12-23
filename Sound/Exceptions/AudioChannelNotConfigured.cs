// SPDX-License-Identifier: Apache-2.0
// © 2024-2026 Depra <n.melnikov@depra.org>

using System;

namespace Depra.Sound
{
	public sealed class AudioChannelNotConfigured : Exception
	{
		public AudioChannelNotConfigured(AudioChannelId channel) :
			base($"Audio channel '{channel}' is not configured in the mixer") { }
	}
}
