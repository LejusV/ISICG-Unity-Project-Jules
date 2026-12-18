using UnityEngine;

public class ExplosionSoundManager : MonoBehaviour
{
    [SerializeField] private AudioClip _toBePlayed;
    [SerializeField] private int _triggerExplosionChanelId;
    [SerializeField] private Vector3EventChannelSO _triggerExplosionEventChanel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _triggerExplosionEventChanel.OnEventRaised += Play;
    }

    void Play(int id, Vector3 pos)
    {
        if (id == _triggerExplosionChanelId)
        {
            AudioSource.PlayClipAtPoint(_toBePlayed, pos, 20f);
        }
    }
}
