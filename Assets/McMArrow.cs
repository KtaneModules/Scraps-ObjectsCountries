using System;
public class McMArrow
{
    public enum ArrowColor
    {
        RED,
        ORANGE,
        YELLOW,
        GREEN,
        CYAN,
        BLUE,
        PURPLE,
        MAGENTA,
        BLACK,
        WHITE,
        GRAY,
        BROWN,
        GOLD
    }

    public enum ArrowDirection
    {
        UP,
        LEFT,
        RIGHT,
        DOWN
    }

    public readonly string port;

    public readonly int count;

    public readonly ArrowColor fill, stroke;

    public readonly int pointingTowards;

    public readonly int awayFrom;

    public readonly ArrowDirection direction;

    public McMArrow(ArrowColor fill, ArrowColor stroke, char portChar, int count, int pointingTowards, ArrowDirection direction)
    {
        this.fill = fill;
        this.stroke = stroke;
        this.count = count;
        this.pointingTowards = pointingTowards;

        switch (direction)
        {
            case ArrowDirection.UP:
                this.awayFrom = this.pointingTowards + 5;
                break;
            case ArrowDirection.LEFT:
                this.awayFrom = this.pointingTowards + 1;
                break;
            case ArrowDirection.RIGHT:
                this.awayFrom = this.pointingTowards - 1;
                break;
            case ArrowDirection.DOWN:
                this.awayFrom = this.pointingTowards - 5;
                break;
        }

        switch (portChar)
        {
            case 'D':
                this.port = "DVI";
                break;
            case 'P':
                this.port = "Parallel";
                break;
            case 'S':
                this.port = "Serial";
                break;
            case '2':
                this.port = "PS2";
                break;
            case 'R':
                this.port = "StereoRCA";
                break;
            case 'J':
                this.port = "RJ45";
                break;
            case ' ':
                this.port = "";
                break;
            default:
                throw new ArgumentException("portChar must be one of the following characters: D, P, S, 2, R, J, space.");
        }
    }
}
