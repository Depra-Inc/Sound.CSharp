// SPDX-License-Identifier: Apache-2.0
// © 2024-2026 Depra <n.melnikov@depra.org>

using System;
using System.Collections.Generic;

namespace Depra.Sound
{
	/// <typeparam name="TRoute">Backend unit that a channel is made of, such as a bus or a mixer group.</typeparam>
	public abstract class RoutedAudioMixer<TRoute> : IAudioMixer
	{
		private readonly HashSet<AudioChannelId> _paused = new();
		private readonly Dictionary<AudioChannelId, TRoute[]> _channels = new();

		protected RoutedAudioMixer(IReadOnlyDictionary<AudioChannelId, TRoute[]> channels)
		{
			if (channels == null)
			{
				throw new ArgumentNullException(nameof(channels));
			}

			var owners = new Dictionary<TRoute, AudioChannelId>();
			foreach (var (channel, routes) in channels)
			{
				if (routes == null || routes.Length == 0)
				{
					throw new ArgumentException($"Audio channel '{channel}' has no routes.", nameof(channels));
				}

				foreach (var route in routes)
				{
					if (route == null)
					{
						throw new ArgumentException($"Audio channel '{channel}' has a null route.", nameof(channels));
					}

					if (!owners.TryAdd(route, channel))
					{
						throw new ArgumentException(
							$"Route '{route}' of audio channel '{channel}' is already used by channel '{owners[route]}'.",
							nameof(channels));
					}
				}

				_channels.Add(channel, (TRoute[])routes.Clone());
			}
		}

		public bool IsPaused(AudioChannelId channel)
		{
			RoutesOf(channel);
			return _paused.Contains(channel);
		}

		public void Pause(AudioChannelId channel)
		{
			var routes = RoutesOf(channel);
			if (_paused.Add(channel))
			{
				SetPaused(routes, true);
			}
		}

		public void Resume(AudioChannelId channel)
		{
			var routes = RoutesOf(channel);
			if (_paused.Remove(channel))
			{
				SetPaused(routes, false);
			}
		}

		public void Stop(AudioChannelId channel)
		{
			foreach (var route in RoutesOf(channel))
			{
				StopRoute(route);
			}
		}

		protected abstract void SetRoutePaused(TRoute route, bool paused);

		protected abstract void StopRoute(TRoute route);

		private void SetPaused(TRoute[] routes, bool paused)
		{
			foreach (var route in routes)
			{
				SetRoutePaused(route, paused);
			}
		}

		private TRoute[] RoutesOf(AudioChannelId channel) => _channels.TryGetValue(channel, out var routes)
			? routes
			: throw new ArgumentException($"Audio channel '{channel}' is not configured.", nameof(channel));
	}
}
