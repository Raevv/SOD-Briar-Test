// Global namespace, like the game's heroes: the game identifies heroes by Type.Name ("Hero_Briar").
// Step 1 placeholder: same behaviour as Hero_Vesper (whose prefab we clone), see Dew.Contents/Hero_Vesper.cs.
public class Hero_Briar : Hero
{
    public override void OnModelLoaded()
    {
        base.OnModelLoaded();
        // Vesper's model shows a hammer in the lobby only; hide it in game like Hero_Vesper does.
        Vesper_LobbyHammer hammer = Visual.model != null ? Visual.model.GetComponentInChildren<Vesper_LobbyHammer>() : null;
        if (hammer != null && hammer.lobbyHammer != null)
        {
            hammer.lobbyHammer.SetActive(false);
        }
    }
}
