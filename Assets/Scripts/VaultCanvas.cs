using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Events;

namespace MoonVault
{
    // All layout coordinates use the centre of the element, measured from the top left.
    public sealed class VaultCanvas
    {
        public readonly RectTransform Root;
        readonly Dictionary<string,Sprite> art = new Dictionary<string,Sprite>();
        readonly Font font;
        public const string White = "FFF5DD", Mint = "81F7DB", Gold = "FFCA69", Ink = "11132D";

        public Image Background;
        public Sprite SpriteFor(string key) { return art[key]; }
        public VaultCanvas(Canvas canvas)
        {
            if(!canvas) canvas = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster)).GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scale = canvas.GetComponent<CanvasScaler>();
            scale.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scale.referenceResolution = new Vector2(1440,810);
            scale.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            var events = new GameObject("Event System", typeof(EventSystem));
            events.GetComponent<EventSystem>().sendNavigationEvents = false;
#if ENABLE_INPUT_SYSTEM
            events.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            events.AddComponent<StandaloneInputModule>();
#endif
            font = Resources.Load<Font>("Inter-SemiBold");
            foreach (var sprite in Resources.LoadAll<Sprite>("Art")) art.Add(sprite.name, sprite);
            Root = canvas.transform.Find("Base 16x9") as RectTransform;
            if (!Root) Root = Node(canvas.transform, "Base 16x9", 0,0,1440,810);
            Root.anchorMin = Root.anchorMax = new Vector2(.5f,.5f);
            Root.anchoredPosition = Vector2.zero;
            if(!Root.GetComponent<RectMask2D>()) Root.gameObject.AddComponent<RectMask2D>();
            var bg=Root.Find("Backdrop");
            Background=bg?bg.GetComponent<Image>():Picture(Root,"MoonCity",720,405,1440,810);
        }

        public static Color Tint(string hex)
        {
            Color c;
            ColorUtility.TryParseHtmlString("#" + hex, out c);
            return c;
        }

        public static RectTransform Node(Transform parent,string name,float x,float y,float w,float h)
        {
            var r = new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
            r.SetParent(parent,false);
            r.anchorMin = r.anchorMax = new Vector2(0,1);
            r.sizeDelta = new Vector2(w,h);
            r.anchoredPosition = new Vector2(x,-y);
            return r;
        }

        public RectTransform Layer(string name) { return Node(Root,name,720,405,1440,810); }

        public Image Picture(Transform parent,string sprite,float x,float y,float w,float h,string color="FFFFFF")
        {
            Image img;
            string template=sprite=="Hero0"?"Hero":sprite=="Coin"?"Coin":sprite=="Guard"||sprite=="Bat"||sprite=="King"||sprite=="Skeleton"||sprite=="Sentinel"?"Enemy":null;
            if(template!=null) {
                img=Object.Instantiate(Resources.Load<GameObject>("Prefabs/"+template),parent,false).GetComponent<Image>();
                img.name=sprite;
                img.rectTransform.sizeDelta=new Vector2(w,h);
                img.rectTransform.anchoredPosition=new Vector2(x,-y);
            } else img=Node(parent,sprite ?? "Panel",x,y,w,h).gameObject.AddComponent<Image>();
            if (sprite != null) img.sprite = art[sprite];
            img.color = Tint(color);
            img.raycastTarget = false;
            return img;
        }

        public Text Label(Transform parent,string content,float x,float y,float w,int size,string color=White)
        {
            var label = Node(parent,"Text",x,y,w,size*1.6f).gameObject.AddComponent<Text>();
            label.font = font;
            label.fontStyle = FontStyle.Normal;
            label.fontSize = size;
            label.color = Tint(color);
            label.alignment = TextAnchor.MiddleCenter;
            label.raycastTarget = false;
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            label.text = content;
            return label;
        }

        public void Button(Transform parent,string title,float x,float y,float width,UnityAction onClick,
            string background="34345C",string foreground=White)
        {
            Picture(parent,null,x,y+5,width,60,"080B20");
            var plate = Picture(parent,null,x,y,width,60,background);
            plate.raycastTarget = true;
            var button = plate.gameObject.AddComponent<Button>();
            button.targetGraphic = plate;
            var colors = button.colors;
            colors.pressedColor = Tint("9998BE");
            colors.highlightedColor = Tint("FFFFFF");
            colors.normalColor = Tint("E9E9F5");
            button.colors = colors;
            button.onClick.AddListener(onClick);
            Label(plate.transform,title,width/2,30,width,21,foreground);
        }
    }
}



