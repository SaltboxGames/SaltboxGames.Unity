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