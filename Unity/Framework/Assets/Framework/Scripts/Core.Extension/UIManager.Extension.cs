using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Framework.Core.Game;

namespace Framework.Core.Extension
{
    public static partial class Extensions
    {
        public static UIOperation OpenUI(this UIManager ui, Enum type, params object[] args)
        {
            return ui.OpenUI(type.GetHashCode(), args);
        }
    
        public static async UniTask<UIOperation> OpenUITask(this UIManager ui, Enum type, params object[] args)
        {
            var info = await ui.OpenUITask(type.GetHashCode(), args);
            return info;
        }

        public static async UniTask<UIOperation> OpenUITask(this UIManager ui, int id, params object[] args)
        {
            var info = ui.OpenUI(id, args);
            if (info == null)
            {
                return null;
            }
		
            await info;
            return info;
        }
    
        public static bool GetUI(this UIManager self, Enum type, out UI ui)
        {
            return self.GetUI(type.GetHashCode(), out ui);
        }
        
        public static bool GetUIOperation(this UIManager self, Enum type, out UIOperation ui)
        {
            return self.GetUIOperation(type.GetHashCode(), out ui);
        }
        
        public static void CloseUI(this UIManager ui, Enum type, bool force = false)
        {
            var flag = force ? UICloseFlag.NormalAndIgnoreClosable : UICloseFlag.Normal;
            CloseUI(ui, type, flag);
        }

        public static void CloseUI(this UIManager ui, Enum type, UICloseFlag flag = UICloseFlag.Normal)
        {
            ui.CloseUI(type.GetHashCode(), flag);
        }
        
        public static void CloseAllUI(this UIManager ui, bool force = false, params Enum[] exclude)
        {
            var flag = force ? UICloseFlag.NormalAndIgnoreClosable : UICloseFlag.Normal;
            CloseAllUI(ui, flag, exclude);
        }
        
        public static void CloseAllUI(this UIManager ui, UICloseFlag flag = UICloseFlag.Normal, params Enum[] exclude)
        {
            List<int> ex = null;
            if (exclude != null && exclude.Length > 0)
            {
                ex = exclude.Select(e => e.GetHashCode()).ToList();
            }
            
            ui.CloseAllUI(flag, ex);
        }
    
        public static bool IsExistUI(this UIManager ui, Enum type)
        {
            return ui.IsExistUI(type.GetHashCode());
        }
    }
}