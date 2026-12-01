using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace JiangNanXiDao2
{
    static class Settings
    {
        public static int maxRound = 30;
        public static int initHandCardNumber = 3;
        // 每回抽取的牌数
        public static int initDrawingCardNumber = 1;
        // Player的文件存放位置
        public static string tempPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "HeroData.json");
    }
}
