using System;
using System.Collections;
using System.Collections.Generic;
using KModkit;
using UnityEngine;
using Wawa.Extensions;
using Wawa.Modules;

public class GGSTjukebox : ModdedModule
{
    private GGSTjCharacter[] roster = new GGSTjCharacter[] {
        new GGSTjCharacter("SOL", GGSTjCharacter.WildAssault.ORANGE, "DDSDSKD", "Need it back, yes, nobody is gone I’m just saying to step it, buddy Do it out of turn\nStrike back (go excited) Get them out of your way (You don’t care) if along the way’s a little sacrifice\nYou are not me, you’re not the law You are not my downfall either If your voices will fill the sky I'll take the wasteland, but I won't be alone, never!"),
        new GGSTjCharacter("KYK", GGSTjCharacter.WildAssault.ORANGE, "HSHSHKS", "Through the darkest sky, groping for the light Like crying for the moon Never-ending black, forgot what I want Never felt that hard to me\nUnder the sacred briars Never stop, just go I don’t care how many more scars I get\nDive the deep blue sea, it is hard to breathe The light goes out again Never-ending road, a place without color That’s the world we can dye"),
        new GGSTjCharacter("MAY", GGSTjCharacter.WildAssault.ORANGE, "DHHKDK", "Over time, most things fade away Isn’t that right? All of the memories dissolve it all The sunshine, the breeze’s song go by\nAn off-season Swallow, so that’s me Non-stop love song I will follow you wherever you go\nAll you need to know is one or two things, or a few I’m alone, but I’m not alone You know that, right?"),
        new GGSTjCharacter("AXL", GGSTjCharacter.WildAssault.ORANGE, "DPDPSP", "A girl passed by a dog's bark, bow wow The smell from that café makes me hungry I knew all about it\nNot much, no prob even if the world doesn't change I'm a cloud that don't have shapes My password is out of the box\nHappiness issued plenty It will soon come out all right There is the conviction by lie, is it so?"),
        new GGSTjCharacter("CHP", GGSTjCharacter.WildAssault.ORANGE, "DKDKDKD", "I stopped counting so long ago; enemies keep coming after me Skill and knowledge, yeah, you've got it all If you ask me, it's all a game of chance\nFight like a tiger, walk in the park Play the hero, till I die Fly like an eagle, soar through the sky! Be free till you die\nLife never goes the way that you want, that's how it is No matter what happens Face it all head on"),
        new GGSTjCharacter("POT", GGSTjCharacter.WildAssault.WHITE, "HHSHH", "Noise fills the burning sky They struggle to testify Justice brings more corpses A disappointing verdict torches\nDiscord presides in society Your society Vantage creeps into society Your society\nCruel inequality Paves way for our future A black and gray system Always dressed to impress"),
};
}
