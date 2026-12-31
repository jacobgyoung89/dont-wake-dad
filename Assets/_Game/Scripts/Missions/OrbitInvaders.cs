using UnityEngine;

// 160 x 112 pixels. One texture, no spectator camera or per-enemy GameObjects.
public sealed class OrbitInvaders
{
    public const int Target = 3600;
    public int Score { get; private set; }
    public bool Won => Score >= Target;
    public bool Lost => lives == 0;
    public float Ship { get; private set; } = 80;
    public float LastX => burstX;
    public float Enemy => enemy.x;
    public bool Active => enemy.y > 0;
    int lives = 3, wave, burstX, burstY;
    float next, reload, age, flash, boom;
    Vector2 enemy, bolt;
    Vector2[] shots = new Vector2[4];
    bool drone;

    public void Retry()
    {
        if (!Lost) return;
        lives = 3;
        Score = wave = 0;
        flash = boom = next = reload = 0;
        Ship = 80;
        bolt = enemy = default;
        System.Array.Clear(shots, 0, shots.Length);
    }

    public enum Sound { None, Fire, Pop, Hit, Clear }

    public Sound Tick(float dt, int steer, bool fire)
    {
        if (Lost || Won) return Sound.None;
        var sound = Sound.None;
        flash -= dt;
        boom -= dt;
        Ship = Mathf.Clamp(Ship + dt * steer * 93, 9, 150);
        next -= dt;
        reload -= dt;
        if (!Active && next <= 0)
        {
            drone = ++wave % 3 == 0;
            enemy = new Vector2(21 + (wave * 47 % 117), 85);
            next = 2;
            age = 0;
        }
        if (fire && reload <= 0)
        {
            for (int i = 0; i < shots.Length; i++)
                if (shots[i].y <= 0)
                {
                    shots[i] = new Vector2(Ship, 19);
                    sound = Sound.Fire;
                    reload = .19f;
                    break;
                }
        }
        if (Active)
        {
            if (age < .74f && age + dt >= .74f && bolt.y <= 0)
                bolt = new Vector2(enemy.x, enemy.y - 5);
            age += dt;
            enemy.y -= dt * (drone ? 24 : 21);
            enemy.x += dt * Mathf.Cos(age * 3) * (drone ? 32 : 12);
        }
        for (int i = 0; i < shots.Length; i++)
        {
            ref Vector2 p = ref shots[i];
            if (p.y <= 0) continue;
            p.y += dt * 157;
            if (Active && Mathf.Abs(p.x - enemy.x) <= 8 && Mathf.Abs(p.y - enemy.y) <= 7)
            {
                burstX = (int)enemy.x;
                burstY = (int)enemy.y;
                boom = .34f;
                enemy = p = default;
                Score += 100;
                sound = Won ? Sound.Clear : Sound.Pop;
            }
            else if (p.y > 93) p = default;
        }
        if (bolt.y > 0) bolt.y -= dt * 53;
        if (!Won && ((Active && enemy.y < 16) ||
            (bolt.y > 7 && bolt.y < 18 && Mathf.Abs(bolt.x - Ship) < 6)))
        {
            if (enemy.y < 16) enemy = default;
            bolt = default;
            if (flash <= 0) { lives--; flash = 1.1f; sound = Sound.Hit; }
        }
        return sound;
    }

    const int W = 160, H = 112;
    Color32[] pixels = new Color32[W * H];
    static Color32 RGB(int c) => new((byte)(c >> 16), (byte)(c >> 8), (byte)c, 255);
    const int Ice=0x72f6e9, Gold=0xffcf66, Pink=0xff608a, White=0xfff3dc;
    const string Letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789 /-";
    // Each octal digit is a 3-pixel scan line, top to bottom.
    const string Font = "25755 65656 34443 65556 74647 74644 34553 55755 72227 11152 55655 44447 57755 57555 25552 65644 25573 65655 34216 72222 55557 55552 55775 55255 55222 71247 75557 26227 71247 71217 55711 74617 74657 71111 75757 75717 00000 11244 00700";

    void Box(int x,int y,int w,int h,int c)
    {
        Color32 col = RGB(c);
        for(int j=Mathf.Max(y,0);j<Mathf.Min(y+h,H);j++)
            for(int i=Mathf.Max(x,0);i<Mathf.Min(x+w,W);i++) pixels[j*W+i]=col;
    }

    void Write(string text,int x,int y,int color,int s=1)
    {
        foreach(char ch in text)
        {
            int i=Letters.IndexOf(ch)*6;
            if(i>=0) for(int row=0;row<5;row++)
                for(int col=0;col<3;col++)
                    if(((Font[i+row]-'0') & (4>>col))!=0) Box(x+col*s,y-row*s,s,s,color);
            x+=4*s;
        }
    }

    int printed = -1;
    string points;
    public void Draw(Texture2D texture, bool powered, bool focused, int volume)
    {
        for(int y=0;y<H;y++)
        {
            Color32 shade=RGB(0x0a1025 + (y/6)*0x010103);
            for(int x=0;x<W;x++) pixels[y*W+x]=shade;
        }
        for(int i=0;i<87;i++) Box((i*73+7)%W,(i*i*29+i*19)%H,1,1,i%4==0?Ice:0x616b98);
        for(int y=-22;y<=22;y++)
        {
            int w=(int)Mathf.Sqrt(484-y*y);
            Box(126-w,63+y,2*w,1,y%6==0?0x573875:0x412f6d);
        }
        for(int i=-32;i<33;i++) Box(126+i,63+i/4,2,1,0xad649b);
        if(!powered || !focused || Lost || Won)
        {
            string title = !powered ? "NO SIGNAL" : Won ? "NEW RECORD" : Lost ? "GAME OVER" : "ORBIT INVADERS";
            string sub = !powered ? "F  CONSOLE ON" : Won ? "E  LEAVE" : Lost ? "SPACE  RETRY" : "E  PLAY";
            Box(7,39,146,40,0x101533);
            Box(7,78,146,1,Ice);
            Box(7,39,146,1,Pink);
            Write(title,81-title.Length*4,68,Gold,2);
            Write(sub,80-sub.Length*2,51,White);
        }
        else
        {
            if(Active)
            {
                int x=(int)enemy.x, y=(int)enemy.y, c=drone?Gold:Pink;
                Box(x-6,y-2,13,5,c); Box(x-3,y+3,7,2,c); Box(x-4,y,9,2,0x150e2a);
                for(int j=-1;j<=1;j+=2)
                {
                    Box(x+j*3,y,1,2,White);
                    Box(x+j*7,y+(drone?-5:1),2,5,c);
                    Box(x+j*4,y-4,2,2,c);
                }
            }
            if(boom>0) for(int i=0;i<8;i++)
            {
                float radius=16-boom*30;
                Box(burstX+(int)(radius*Mathf.Cos(i*.785f)),burstY+(int)(radius*Mathf.Sin(i*.785f)),2,2,Gold);
            }
            if(bolt.y>0) Box((int)bolt.x-1,(int)bolt.y,3,5,Pink);
            foreach(var p in shots) if(p.y>0) Box((int)p.x,(int)p.y,1,5,Gold);
            int a=(int)Ship;
            int hull=flash>0 && (int)(flash*10)%2==0?Pink:Ice;
            for(int i=0;i<6;i++) Box(a-i,18-i,2*i+1,1,hull);
            Box(a-7,10,15,3,hull);Box(a-1,13,3,3,White);Box(a-2,7,5,3,Gold);
        }
        Box(0,95,W,17,0x091122);
        if(printed!=Score){printed=Score;points=Score.ToString("0000");}
        Write(points,6,106,Ice,2); Write("/3600",40,106,White,2);
        for(int i=0;i<lives;i++) Box(92+i*7,100,5,6,Pink);
        Write("VOL",121,105,White);
        if(volume==0) Write("X",142,105,Pink);
        for(int i=0;i<volume;i++) Box(136+i*5,100,3,3+2*i,volume==3?Pink:Gold);
        texture.SetPixels32(pixels);
        texture.Apply(false);
    }
}
