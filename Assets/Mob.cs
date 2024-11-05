using UnityEngine;
public class Mob
{
    public enum Behavior
    {
        HOSTILE,
        NEUTRAL,
        PASSIVE
    }

    public enum Type
    {
        ANIMAL,
        UNDEAD,
        WATER_BASED,
        NETHER,
        ARTHROPOD,
        ILLAGER
    }

    public enum View
    {
        ISOMETRIC,
        FACE,
        SPAWN_EGG
    }

    public readonly string name;

    public readonly Behavior behavior;

    public readonly Type type;

    public View view;

    public Material[] views;


    public static char[] prefixes = new char[] { 'I', 'F', 'S' };

    public Mob(string name, params Texture2D[] textures)
    {
        this.views = new Material[3];
        this.name = name;
        for (int i = 0; i < 3; i++)
        {
            this.views[i] = new Material(Shader.Find("KT/Transparent/Mobile Diffuse Underlay200"));
            this.views[i].mainTexture = textures[i];
        }
        this.view = (View)UnityEngine.Random.Range(0, 3);
        switch (this.name)
        {
            case "Allay":
                this.behavior = Behavior.PASSIVE;
                this.type = Type.ILLAGER;
                break;
            case "Armadillo":
                this.behavior = Behavior.PASSIVE;
                this.type = Type.ANIMAL;
                break;
            case "Axolotl":
                this.behavior = Behavior.PASSIVE;
                this.type = Type.WATER_BASED;
                break;
            case "Bat":
                this.behavior = Behavior.PASSIVE;
                this.type = Type.ANIMAL;
                break;
            case "Bee":
                this.behavior = Behavior.NEUTRAL;
                this.type = Type.ANIMAL;
                break;
            case "Blaze":
                this.behavior = Behavior.HOSTILE;
                this.type = Type.NETHER;
                break;
            case "Bogged":
                this.behavior = Behavior.HOSTILE;
                this.type = Type.UNDEAD;
                break;
            case "Breeze":
                this.behavior = Behavior.HOSTILE;
                this.type = Type.ANIMAL;
                break;
            case "Cat":
                this.behavior = Behavior.PASSIVE;
                this.type = Type.ANIMAL;
                break;
            case "Chicken":
                this.behavior = Behavior.PASSIVE;
                this.type = Type.ANIMAL;
                break;
            case "Cow":
                this.behavior = Behavior.PASSIVE;
                this.type = Type.ANIMAL;
                break;
            case "Creeper":
                this.behavior = Behavior.HOSTILE;
                this.type = Type.ARTHROPOD;
                break;
            case "Dolphin":
                this.behavior = Behavior.NEUTRAL;
                this.type = Type.WATER_BASED;
                break;
            case "Donkey":
                this.behavior = Behavior.PASSIVE;
                this.type = Type.ANIMAL;
                break;
            case "Drowned":
                this.behavior = Behavior.HOSTILE;
                this.type = Type.WATER_BASED;
                break;
            case "Enderman":
                this.behavior = Behavior.NEUTRAL;
                this.type = Type.ANIMAL;
                break;
            case "Fox":
                this.behavior = Behavior.NEUTRAL;
                this.type = Type.ANIMAL;
                break;
            case "Frog":
                this.behavior = Behavior.PASSIVE;
                this.type = Type.ANIMAL;
                break;
            case "Ghast":
                this.behavior = Behavior.HOSTILE;
                this.type = Type.NETHER;
                break;
            case "Goat":
                this.behavior = Behavior.NEUTRAL;
                this.type = Type.ANIMAL;
                break;
            case "Guardian":
                this.behavior = Behavior.HOSTILE;
                this.type = Type.WATER_BASED;
                break;
            case "Hoglin":
                this.behavior = Behavior.HOSTILE;
                this.type = Type.NETHER;
                break;
            case "Horse":
                this.behavior = Behavior.PASSIVE;
                this.type = Type.ANIMAL;
                break;
            case "Iron Golem":
                this.behavior = Behavior.NEUTRAL;
                this.type = Type.ILLAGER;
                break;
            case "Llama":
                this.behavior = Behavior.NEUTRAL;
                this.type = Type.ANIMAL;
                break;
            case "Panda":
                this.behavior = Behavior.NEUTRAL;
                this.type = Type.ANIMAL;
                break;
            case "Parrot":
                this.behavior = Behavior.PASSIVE;
                this.type = Type.ANIMAL;
                break;
            case "Phantom":
                this.behavior = Behavior.HOSTILE;
                this.type = Type.ANIMAL;
                break;
            case "Pig":
                this.behavior = Behavior.PASSIVE;
                this.type = Type.ANIMAL;
                break;
            case "Piglin":
                this.behavior = Behavior.NEUTRAL;
                this.type = Type.NETHER;
                break;
            case "Pillager":
                this.behavior = Behavior.HOSTILE;
                this.type = Type.ILLAGER;
                break;
            case "Polar Bear":
                this.behavior = Behavior.NEUTRAL;
                this.type = Type.ANIMAL;
                break;
            case "Pufferfish":
                this.behavior = Behavior.NEUTRAL;
                this.type = Type.WATER_BASED;
                break;
            case "Rabbit":
                this.behavior = Behavior.PASSIVE;
                this.type = Type.ANIMAL;
                break;
            case "Ravager":
                this.behavior = Behavior.HOSTILE;
                this.type = Type.ILLAGER;
                break;
            case "Sheep":
                this.behavior = Behavior.PASSIVE;
                this.type = Type.ANIMAL;
                break;
            case "Shulker":
                this.behavior = Behavior.HOSTILE;
                this.type = Type.ANIMAL;
                break;
            case "Skeleton":
                this.behavior = Behavior.HOSTILE;
                this.type = Type.UNDEAD;
                break;
            case "Slime":
                this.behavior = Behavior.HOSTILE;
                this.type = Type.ANIMAL;
                break;
            case "Sniffer":
                this.behavior = Behavior.PASSIVE;
                this.type = Type.ANIMAL;
                break;
            case "Snow Golem":
                this.behavior = Behavior.PASSIVE;
                this.type = Type.UNDEAD;
                break;
            case "Spider":
                this.behavior = Behavior.NEUTRAL;
                this.type = Type.ARTHROPOD;
                break;
            case "Squid":
                this.behavior = Behavior.PASSIVE;
                this.type = Type.WATER_BASED;
                break;
            case "Strider":
                this.behavior = Behavior.PASSIVE;
                this.type = Type.NETHER;
                break;
            case "Vex":
                this.behavior = Behavior.HOSTILE;
                this.type = Type.ILLAGER;
                break;
            case "Villager":
                this.behavior = Behavior.PASSIVE;
                this.type = Type.ILLAGER;
                break;
            case "Warden":
                this.behavior = Behavior.HOSTILE;
                this.type = Type.UNDEAD;
                break;
            case "Witch":
                this.behavior = Behavior.HOSTILE;
                this.type = Type.ILLAGER;
                break;
            case "Wither Skeleton":
                this.behavior = Behavior.HOSTILE;
                this.type = Type.NETHER;
                break;
            case "Wolf":
                this.behavior = Behavior.NEUTRAL;
                this.type = Type.ANIMAL;
                break;
            case "Zoglin":
                this.behavior = Behavior.HOSTILE;
                this.type = Type.UNDEAD;
                break;
            case "Zombie":
                this.behavior = Behavior.HOSTILE;
                this.type = Type.UNDEAD;
                break;
            case "Zombie Villager":
                this.behavior = Behavior.HOSTILE;
                this.type = Type.UNDEAD;
                break;
            case "Zombified Piglin":
                this.behavior = Behavior.NEUTRAL;
                this.type = Type.UNDEAD;
                break;
        }
    }
}
