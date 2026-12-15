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
using SaltboxGames.Core.Services;
using SaltboxGames.Core.Shims;
using SaltboxGames.Unity.Extensions;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace SaltboxGames.Unity.SceneLoading
{
    public static class SceneLoader
    {
        public static async ValueTask<SceneHandle> Load(string address, IServiceScope parent = null)
        {
            SceneInstance loadedScene = await LoadSceneAsync(address);
            return await InitializeScene(loadedScene, parent);
        }
        
        public static async ValueTask<SceneHandle> Load(AssetReferenceScene scene, IServiceScope parent = null)
        {
            SceneInstance loadedScene = await LoadSceneAsync(scene._sceneGuid);
            return await InitializeScene(loadedScene, parent);
        }

        public static async ValueTask<SceneHandle> Load(SafeGuid sceneId, IServiceScope parent = null)
        {
            SceneInstance loadedScene = await LoadSceneAsync(sceneId);
            return await InitializeScene(loadedScene, parent);
        }

        private static async ValueTask<SceneHandle> InitializeScene(SceneInstance loadedScene, IServiceScope parent)
        {
            if (!loadedScene.Scene.TryGetRootComponent(out SceneRoot root))
            {
                throw new MissingSceneRootException();
            }

            root.SceneInstanceId = SafeGuid.NewGuid();

            IServiceScope sceneScope = root.Services;
            parent?.AttachScope(sceneScope);

            await root.Initialize();
            await sceneScope.InitializeAsync();
            await sceneScope.StartServices();

            return new SceneHandle(loadedScene, root);
        }

        internal static async ValueTask Unload(SceneHandle handle)
        {
            SceneRoot root = handle.Root;
            
            await root.Shutdown();
            await root.Services.ShutdownAsync();
            
            AsyncOperationHandle<SceneInstance> operation = Addressables.UnloadSceneAsync(handle.SceneInstance, autoReleaseHandle: false);
            try
            {
                await operation.Task;
            }
            finally
            {
                Addressables.Release(operation);
            }
        }
        
        private static async ValueTask<SceneInstance> LoadSceneAsync(object key)
        {
            AsyncOperationHandle<SceneInstance> handle = Addressables.LoadSceneAsync(key, LoadSceneMode.Additive);
            if (handle.IsDone)
            {
                return handle.Result;
            }
            
            return await handle.Task;
        }
    }

    public sealed class MissingSceneRootException : Exception
    {
    }
}

#endif
