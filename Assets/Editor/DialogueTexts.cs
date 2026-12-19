using UnityEditor;
using UnityEngine;

namespace Kibir.EditorTools
{
    /// <summary>
    /// Konuşmaların ilk hali. Assets/Dialogues altında olmayan dosyalar buradan oluşturulur;
    /// var olanlara asla dokunulmaz, metinleri inspector'dan değiştirebilirsin.
    /// </summary>
    public static class DialogueTexts
    {
        public const string MerchantFirst = "merchant_first";
        public const string MerchantRepeat = "merchant_repeat";
        public const string VillagerWell = "villager_well";
        public const string VillagerSky = "villager_sky";

        private const string Merchant = "Peçeli Tüccar";
        private const string Villager = "Köylü";
        private const string Erlik = "Erlik";

        public static void CreateMissing()
        {
            Create(MerchantFirst,
                Merchant, "Gökten biri düştü dediler. İnanmamıştım.",
                Erlik, "Burayı ben yarattım. Bu hale nasıl geldi?",
                Merchant, "Yukarıdakiler adaları uçmasın diye toprağımıza kazık çaktı. İçinden sızan büyü hepimizi tüketiyor.",
                Erlik, "Göğe dönmem gerek.",
                Merchant, "Demek hâlâ yukarı bakıyorsun... Boş elle o kadar uzağa gidemezsin. Al bunu.",
                Merchant, "Sıradan bir kılıç. Ama bizim elimizden çıktı.",
                "", "Kılıcı aldın. Vurmak için J'ye bas.");
            Create(MerchantRepeat,
                Merchant, "Altın parlayan yerde uzun durma. Kazıklar kimseyi tanımaz, seni bile.");
            Create(VillagerWell,
                Villager, "Kuyudan altın akıyor artık. İlk gün sevinmiştik.");
            Create(VillagerSky,
                Villager, "Çocukken bize yukarıda biri var derlerdi. Bizi görüyormuş. Görüyorsa neden gelmedi?");
        }

        public static Dialogue Load(string name)
        {
            return AssetDatabase.LoadAssetAtPath<Dialogue>(PathOf(name));
        }

        private static string PathOf(string name)
        {
            return $"{KibirPaths.Dialogues}/{name}.asset";
        }

        /// <param name="speakersAndTexts">Sırayla: konuşan, söz, konuşan, söz...</param>
        private static void Create(string name, params string[] speakersAndTexts)
        {
            if (Load(name) != null) return;

            Dialogue dialogue = ScriptableObject.CreateInstance<Dialogue>();
            dialogue.lines = new Dialogue.Line[speakersAndTexts.Length / 2];
            for (int i = 0; i < dialogue.lines.Length; i++)
            {
                dialogue.lines[i] = new Dialogue.Line { speaker = speakersAndTexts[i * 2], text = speakersAndTexts[i * 2 + 1] };
            }
            AssetDatabase.CreateAsset(dialogue, PathOf(name));
        }
    }
}
