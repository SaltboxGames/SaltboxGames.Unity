// SPDX-License-Identifier: MPL-2.0
/*
 * Copyright (c) 2026 Saltbox Games Cooperative
 *
 * This Source Code Form is subject to the terms of the Mozilla Public
 * License, v. 2.0. If a copy of the MPL was not distributed with this
 * file, You can obtain one at https://mozilla.org/MPL/2.0/.
 */

#if ADDRESSABLES_2_OR_NEWER

using System;
using System.Threading.Tasks;
using UnityEngine.ResourceManagement.ResourceProviders;

namespace SaltboxGames.Unity.SceneLoading
{
    public enum SceneState
    {
        Stopped,
        Starting,
        Started,
        Stopping,
        Faulted,
        Disposed
    }

    public sealed class SceneHandle : IAsyncDisposable
    {
        internal readonly SceneRoot Root;
        internal readonly SceneInstance SceneInstance;
        
        private SceneState state = SceneState.Stopped;
        public SceneState State => state;
        
        
        private TaskCompletionSource<bool> completion;
        public Task Completion => completion.Task;

        internal SceneHandle(SceneInstance sceneInstance, SceneRoot root)
        {
            SceneInstance = sceneInstance;
            Root = root;

            Root.Completed += OnRootCompleted;
        }

        public async ValueTask Start()
        {
            if (state != SceneState.Stopped)
            {
                throw new InvalidOperationException($"Cannot start scene in state {state}.");
            }

            state = SceneState.Starting;
            completion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

            try
            {
                await Root.TransitionIn();
                Root.SceneStart();

                state = SceneState.Started;
            }
            catch
            {
                state = SceneState.Faulted;
                throw;
            }
        }

        public async ValueTask Stop()
        {
            if (state != SceneState.Started)
            {
                throw new InvalidOperationException($"Cannot stop scene in state {state}.");
            }

            state = SceneState.Stopping;
            try
            {
                Root.SceneStop();
                await Root.TransitionOut();

                state = SceneState.Stopped;
                completion.TrySetResult(true);
            }
            catch
            {
                state = SceneState.Faulted;
                throw;
            }
        }

        private void OnRootCompleted()
        {
            if (state == SceneState.Started)
            {
                completion.TrySetResult(true);
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (state == SceneState.Disposed)
            {
                return;
            }

            if (state != SceneState.Stopped)
            {
                throw new InvalidOperationException($"Cannot dispose scene in state {state}. Stop it first.");
            }
            
            state = SceneState.Disposed;
            Root.Completed -= OnRootCompleted;

            await SceneLoader.Unload(this);
        }
        
    }
}

#endif
