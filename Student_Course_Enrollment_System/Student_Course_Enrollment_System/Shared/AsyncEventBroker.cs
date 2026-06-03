using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CourseManagementSystem.Shared;

/// <summary>
/// A generic asynchronous delegate representing an async event handler.
/// </summary>
public delegate Task AsyncEventHandler<TSender, TEventArgs>(TSender sender, TEventArgs e) where TEventArgs : EventArgs;

/// <summary>
/// A high-performance, thread-safe generic asynchronous event broker that solves C# 'async void' limitations
/// by enabling handlers to return a Task that can be awaited during event invocation.
/// </summary>
public static class AsyncEventBroker
{
    public static class Publisher<TEventArgs> where TEventArgs : EventArgs
    {
        private static readonly List<Func<object, TEventArgs, Task>> _handlers = new();
        private static readonly object _lock = new();

        /// <summary>
        /// Registers a generic asynchronous event handler.
        /// </summary>
        public static void Subscribe(Func<object, TEventArgs, Task> handler)
        {
            if (handler == null) throw new ArgumentNullException(nameof(handler));
            lock (_lock)
            {
                if (!_handlers.Contains(handler))
                {
                    _handlers.Add(handler);
                }
            }
        }

        /// <summary>
        /// Unregisters a previously registered asynchronous event handler.
        /// </summary>
        public static void Unsubscribe(Func<object, TEventArgs, Task> handler)
        {
            if (handler == null) throw new ArgumentNullException(nameof(handler));
            lock (_lock)
            {
                _handlers.Remove(handler);
            }
        }

        /// <summary>
        /// Raises the asynchronous event and awaits execution of all subscribed handlers concurrently.
        /// </summary>
        public static async Task RaiseAsync(object sender, TEventArgs e)
        {
            List<Func<object, TEventArgs, Task>> handlersToInvoke;
            lock (_lock)
            {
                handlersToInvoke = _handlers.ToList();
            }

            if (handlersToInvoke.Count == 0) return;

            // Execute all handlers concurrently using Task.WhenAll
            var tasks = handlersToInvoke.Select(handler => handler(sender, e));
            await Task.WhenAll(tasks);
        }
    }
}
