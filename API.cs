using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace Launcher
{
    public class API
    {

        /// <summary>
        /// API REST GET
        /// Ceci permet de récupérer des données JSON stockées sur un serveur distant.
        /// Récupération asynchrone des données JSON afin de ne pas bloquer le thread UI pendant les requêtes HTTP.
        /// </summary>
        /// <returns></returns>
        public static async Task RecupActualites()
        {
            HttpClient client = new HttpClient();
            string reponse = await client.GetStringAsync("https://papinkworld.nurezee.com/json/actualites.json");

            JsonDocument docActualites = JsonDocument.Parse(reponse);

            JsonElement racine = docActualites.RootElement;

            MainWindow.info1Actualites = racine.GetProperty("Info_1").GetString();
            MainWindow.info2Actualites = racine.GetProperty("Info_2").GetString();

        }


        public static async Task RecupAnnonces()
        {
            HttpClient client = new HttpClient();
            string reponse = await client.GetStringAsync("https://papinkworld.nurezee.com/json/annonces.json");

            JsonDocument docAnnonces = JsonDocument.Parse(reponse);

            JsonElement racine = docAnnonces.RootElement;

            MainWindow.info1Annonces = racine.GetProperty("Info_1").GetString();
            MainWindow.info2Annonces = racine.GetProperty("Info_2").GetString();
        }

        public static async Task RecupererVersionDisponible(int choice)
        {
            HttpClient client = new HttpClient();

            string url = "https://papinkworld.nurezee.com/json/main_infos.json";

            string reponse = await client.GetStringAsync(url);

            JsonDocument document = JsonDocument.Parse(reponse);
            JsonElement racine = document.RootElement;

            double? version = racine.GetProperty("version").GetDouble();
            double? LauncherLog = racine.GetProperty("log").GetDouble();
            string? LauncherLogText = racine.GetProperty("text").GetString();

            if (version != null && choice == 1)
            {
                SettingsandInfos.Instance.lblVersionDuJeu.Content = $"PapInkWorld Available Version : {version}";
            }


            if (LauncherLog != null && choice == 2)
            {
                SettingsandInfos.LauncherLogVersion = LauncherLog?.ToString("0.00");
                SettingsandInfos.LauncherLogText = LauncherLogText;
            }

            if (version != null && choice == 3)
            {
                MainWindow.Instance.lblVersion.Content = $"PapInkWorld Available Version : {version}";
            }
        }

        
        /// <summary>
        /// Lien de redirection.
        /// </summary>
        /// <param name="lien"></param>
        public static void LiensdeRedirection(string lien)
        {
            var url = lien;

            ProcessStartInfo infos = new ProcessStartInfo();
            infos.FileName = url;
            infos.UseShellExecute = true;

            Process.Start(infos);
        }
    }
}
