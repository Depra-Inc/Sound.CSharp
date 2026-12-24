// SPDX-License-Identifier: Apache-2.0
// © 2024-2026 Depra <n.melnikov@depra.org>

using System;

namespace Depra.Sound
{
	public sealed class AudioRouteAlreadyUsed : Exception
	{
		public AudioRouteAlreadyUsed(AudioChannelId channel, object route) :
			base($"Route '{route}' of audio channel '{channel}' is already used") { }
	}
}
