// SPDX-License-Identifier: Apache-2.0
// © 2024-2026 Depra <n.melnikov@depra.org>

namespace Depra.Sound
{
	/// <summary>
	/// Controls every sound routed to a channel, no matter who started it.
	/// Pause is a channel state: sounds started while it is paused wait for <see cref="Resume"/>.
	/// </summary>
	public interface IAudioMixer
	{
		bool IsPaused(AudioChannelId channel);

		void Pause(AudioChannelId channel);

		void Resume(AudioChannelId channel);

		/// <summary>Stops current sounds immediately and keeps the paused state.</summary>
		void Stop(AudioChannelId channel);
	}
}
