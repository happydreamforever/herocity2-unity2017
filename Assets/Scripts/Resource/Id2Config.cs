namespace Resource
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>
    ///  类型-配置处理类
    /// @author : tianyt
    /// </summary>
    public static class Id2Config
    {
        private static Dictionary<string, string> _goodsList;
        private static Hashtable _newSceneList;
        private static Hashtable _npcList; //App.cs下载rolelist.json文件
        private static MonoBehaviour mainBehaviour;
        private static readonly WaitForSeconds timeWaitForDownload = new WaitForSeconds(1f);

        private static void CheckDone()
        {
        }

        private static string ConvertRoleConfig(string oldconfig)
        {
            char[] separator = new char[] { '|' };
            string[] strArray = oldconfig.Split(separator);
            string str2 = strArray[0];
            Hashtable json = (Hashtable) MiniJSON.JsonDecode(strArray[1].ToString());
            ArrayList list = (ArrayList) json["part_arr"];
            json.Add("gender", str2);
            for (int i = 0; i < 4; i++)
            {
                list[i] = Goods2RoleParts(list[i].ToString(), i);
            }
            json["part_arr"] = list;
            return MiniJSON.JsonEncode(json);
        }

        public static Hashtable GetSceneConfig(string res_id)
        {
            Hashtable hashtable = null;
            if (_newSceneList.ContainsKey(res_id))
            {
                hashtable = _newSceneList[res_id] as Hashtable;
            }
            if ((hashtable != null) && !hashtable.ContainsKey("id"))
            {
                hashtable.Add("id", res_id);
            }
            if ((res_id == "55555") && !hashtable.ContainsKey("main_scene"))
            {
                hashtable.Add("main_scene", false);
            }
            return hashtable;
        }

        private static string Goods2RoleParts(string goodsID, int id)
        {
            if (id == 0)
            {
                return ("head_0" + goodsID);
            }
            if (goodsID == "99")
            {
                switch (id)
                {
                    case 1:
                        return "top_99";

                    case 2:
                        return "pants_99";

                    case 3:
                        return string.Empty;
                }
                return string.Empty;
            }
            string str = id2config(ConfigType.Goods, goodsID);
            if (string.IsNullOrEmpty(str))
            {
                switch (id)
                {
                    case 1:
                        return "top_01";

                    case 2:
                        return "pants_01";

                    case 3:
                        return string.Empty;
                }
                return string.Empty;
            }
            Hashtable hashtable = (Hashtable) MiniJSON.JsonDecode(str);
            return hashtable["rolepart"].ToString();
        }

        public static string id2config(ConfigType type, string res_id)
        {
            switch (type)
            {
                case ConfigType.Role:
                    return ConvertRoleConfig(res_id);

                case ConfigType.Goods:
                    if (!_goodsList.ContainsKey(res_id))
                    {
                        return string.Empty;
                    }
                    return _goodsList[res_id];

                case ConfigType.Npc:
                    if (!_npcList.ContainsKey(res_id))
                    {
                        return string.Empty;
                    }
                    return _npcList[res_id].ToString();

                case ConfigType.Special:
                    return res_id;

                case ConfigType.Single:
                    return res_id;

                case ConfigType.Flag:
                    return res_id;

                case ConfigType.NewScene:
                    if (!_newSceneList.ContainsKey(res_id))
                    {
                        return string.Empty;
                    }
                    return res_id;
            }
            return string.Empty;
        }

        public static void InitConfigList4Goods(AssetBundle goodsAb)
        {
            string[] content = ((StringHolder) goodsAb.LoadAsset("goodsList", typeof(StringHolder))).content;
            _goodsList = new Dictionary<string, string>();
            foreach (string str in content)
            {
                char[] separator = new char[] { '|' };
                string[] strArray3 = str.Split(separator);
                string str2 = strArray3[0];
                string str3 = strArray3[1];
                _goodsList[str2] = str3;
            }
            CheckDone();
        }

        public static void InitConfigList4NewScene(string newsSceneList)
        {
            _newSceneList = MiniJSON.JsonDecode(newsSceneList) as Hashtable;
            CheckDone();
        }

        public static void InitConfigList4Npc(string npcList)
        {
            _npcList = (Hashtable) ((Hashtable) MiniJSON.JsonDecode(npcList))["npclist"];
            CheckDone();
        }

        public enum ConfigType
        {
            Role,
            Goods,
            Npc,
            Special,
            Single,
            Flag,
            NewScene
        }
    }
}

