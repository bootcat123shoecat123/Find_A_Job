using System.Collections.Generic;
using UnityEngine;
using static SupSystem.SoundController;

[CreateAssetMenu(fileName = "SoundList", menuName = "Scriptable Objects/SoundListScript")]
public class SoundListScript : ScriptableObject
{
    public List<AudioClip> BGM;
    public List<AudioClip> SE;
    public List<AudioClip> Sound;
    public List<AudioClip> Special;
    List<AudioClip> targetList = null;

    public List<AudioClip> SwitchSound(SoundChannel audioType) {
        
        switch (audioType)
        {

            case SoundChannel.BGM:
                targetList = BGM;
                break;
            case SoundChannel.SE:
                targetList = SE;

                break;
            case SoundChannel.Sound:

                targetList = Sound;
                break;
            case SoundChannel.Special:
                targetList = Special;
                break;
            default:
                Debug.LogError("Don't input other type without List.");
                break;
        }

        return targetList;
    }
}
