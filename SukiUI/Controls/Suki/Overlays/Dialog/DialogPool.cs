using System.Collections.Concurrent;
using System.Collections.Generic;
using SukiUI.Controls;
using SukiUI.Dialogs;

namespace SukiUI.Helpers
{
    internal static class DialogPool
    {
        private static readonly ConcurrentStack<ISukiDialog> Pool = new();

        static DialogPool()
        {
            Pool.Push(new SukiDialog());
            Pool.Push(new SukiDialog());
        }

        private static bool IsAttached(ISukiDialog dialog)
            => dialog is Avalonia.Visual visual && visual.Parent != null;

        internal static ISukiDialog Get()
        {
            while (Pool.TryPop(out var item))
            {
                if (IsAttached(item)) continue;

                item.ResetToDefault();
                return item;
            }

            return new SukiDialog();
        }

        internal static void Return(ISukiDialog dialog)
        {
            if (IsAttached(dialog)) return;

            Pool.Push(dialog);
        }

        internal static void Return(IEnumerable<ISukiDialog> dialogs)
        {
            foreach (var dialog in dialogs)
            {
                if (IsAttached(dialog)) continue;
                Pool.Push(dialog);
            }
        }
    }
}