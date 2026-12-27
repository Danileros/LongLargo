using Il2Cpp;
using Il2CppInterop.Runtime.Attributes;
using LongLargo.Extensions;
using LongLargo.Models;
using LongLargo.Utils;
using MelonLoader;
using UnityEngine;
using Random = UnityEngine.Random;

namespace LongLargo.Managers;

// TODO: Make this class fully responsible for exploration music (reroute PlayNext for Main, disable SceneMusicManager)
[RegisterTypeInIl2Cpp]
public class ExplorationMusicManager : MonoBehaviour
{
    public static ExplorationMusicManager instance;
    private float m_DelayRange = 60 * 15;
    private float m_MinimalDelay = 60;
    private float m_TimeToPlayNextExploreMusic;
    
    private void Awake()
    {
        instance = this;
        m_DelayRange *= SettingsManager.Settings.ExplorationDelay / 100f;
        this.ResetExploreMusicTimer();
        
        Main.DebugManager.RegisterDebugCommand("ll_debug_timer2", DebugOutput);
    }

    public void OnDestroy()
    {
        Main.DebugManager.UnregisterDebugCommand("ll_debug_timer2");
        Main.Logger.Debug("[ExplorationMusicManager] destroyed");
    }

    private void Update()
    {
        if (GameManager.m_IsPaused)
        {
            return;
        }

        if (Main.IsModDisabled() || SettingsManager.Settings.ExplorationMusicMode == EExplorationMusicMode.Suppress)
        {
            ResetExploreMusicTimer();
            return;
        }

        if (Main.AudioPlayer.IsPlaying)
        {
            return;
        }

        if (Time.time > this.m_TimeToPlayNextExploreMusic)
        {
            this.PlayExploreMusic();
        }
    }
    
    [HideFromIl2Cpp]
    public void PlayExploreMusic()
    {
        var situation = SituationTypeExtensions.GetExplorationSituation();
        (var soundtrack, _) = Main.PlaylistManager.GetExplorationSoundtrack(situation, excludeVanillaMusic: true);

        if (SettingsManager.Settings.ExplorationBuildingOutdoorsTrackEnabled
            && (soundtrack == null || soundtrack == Main.PlaylistManager.LongSilence)
            && ScenesHelper.GetLocationType(GameManager.m_ActiveScene).HasFlag(FLocationType.Building))
        {
            try
            {
                var region = GameManager.TryGetCurrentRegionName();
                if (!string.IsNullOrEmpty(region))
                {
                    (soundtrack, _) = Main.PlaylistManager.GetExplorationSoundtrack(situation, region, excludeVanillaMusic: true);
                }

            }
            catch (Exception e)
            {
                Main.Logger.Debug($"TryGetCurrentRegionName throws an error: {e.Message}");
            }
        }
        
        Main.Logger.Debug($"[CustomSceneMusicManager] Choosing clip {soundtrack?.TrackName ?? "LongSilence"}");
        
        Main.AudioPlayer.PlaySoft(soundtrack, situation);
        var duration = (soundtrack?.Clip?.length ?? 0f) < 60 ? 60f : (float)soundtrack.Clip.length;
        m_TimeToPlayNextExploreMusic
            = Time.time + duration + Random.Range(m_MinimalDelay, m_MinimalDelay + m_DelayRange);
    }

    [HideFromIl2Cpp]
    public void ResetExploreMusicTimer()
    {
        this.m_TimeToPlayNextExploreMusic = Time.time + Random.Range(m_MinimalDelay, m_MinimalDelay + m_DelayRange);
    }

    [HideFromIl2Cpp]
    public string DebugOutput()
    {
        return $"Next at: {m_TimeToPlayNextExploreMusic - Time.time:F}";
    }
}