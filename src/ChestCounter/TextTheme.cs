namespace ChestCounter;

/// <summary>
/// The "text" look of the window: a terminal-style theme in the spirit of system24 (Vencord / Discord) and the Spicetify
/// Text theme. Square panels outlined by thin borders, a small lowercase label set into each panel's top border,
/// monospace text (DM Mono, embedded), one accent color. Loaded after the page's own styles, which it overrides.
/// </summary>
public static class TextTheme
{
    // Main color #7227FE: borders, the selected tab, filled buttons (white text on it: 6.1:1), bars and switches.
    // On the dark background it is too dark for small text (3:1), so accent text uses the same color mixed with 35 %
    // white: #A373FE (5.7:1).
    private const string Css = """
        :root{--bg:#141414;--panel:#141414;--ink:#d4d4d4;--muted:#9a9a9a;--title:#e8e8e8;--card:#141414;--cink:#d4d4d4;--cmuted:#9a9a9a;--line:#2e2e2e;--track:#1f1f1f;--gold:#7227fe;--accent:#7227fe;--accent-text:#a373fe;--hover:#1c1c1c;--team:#7227fe;--warn:#ff7a8a;--ok:#7dcfa0;--yellow:#e5c07b;--blue:#79c0ff;color-scheme:dark}
        body{font:400 14px/1.6 "DM Mono",ui-monospace,"Cascadia Mono",Consolas,monospace;letter-spacing:-.02em;-webkit-font-smoothing:antialiased}
        .pirate,.num,button,select,input,nav button,button.b,select,input[type=text],input[type=number]{font-family:"DM Mono",ui-monospace,"Cascadia Mono",Consolas,monospace!important;font-stretch:normal}
        main{gap:22px;padding-top:18px}
        #app,#view{gap:22px}
        /* header: "> fortnite chest counter", the chest drawn in outline */
        header{border-bottom:2px solid var(--line);padding-bottom:12px}
        h1{font-size:22px;font-weight:500;color:var(--title);text-transform:lowercase;letter-spacing:-.03em}
        h1::before{content:"> ";color:var(--accent-text)}
        .brand svg rect,.brand svg path{fill:none;stroke:var(--accent);stroke-width:3}
        .brand svg rect[x="24"]{fill:var(--accent);stroke:none}
        .who,.who select{color:var(--muted);font-size:13px}
        .who select{border:1px solid var(--line);border-radius:0;background:var(--bg)}
        .who select option{color:var(--ink);background:var(--bg)}
        .pill{border-radius:0;background:transparent;border:1px solid var(--line);color:var(--muted);font-weight:400;font-size:13px;padding:4px 10px}
        .pill i{border-radius:0;width:8px;height:8px;background:var(--ok)}
        .pill.live i{background:var(--warn)}.pill.busy i{background:var(--yellow)}.pill.warn i{background:var(--warn)}
        /* tabs: [ home ] [ report ] ..., the selected one in the accent color */
        nav{gap:2px}
        nav button{min-height:36px;padding:4px 10px;border:0;border-radius:0;background:transparent;color:var(--muted);font-weight:400;font-size:14px;text-transform:lowercase}
        nav button::before{content:"[ ";color:var(--line)}nav button::after{content:" ]";color:var(--line)}
        nav button:hover{color:var(--ink);background:var(--hover)}
        nav button.on{background:transparent;color:var(--accent-text)}
        nav button.on::before,nav button.on::after{color:var(--accent)}
        nav button:focus-visible{outline:1px solid var(--accent);outline-offset:0}
        /* panels: square, thin border, label in the top border */
        .tile,.card,dialog{border-radius:0;background:var(--panel);color:var(--ink);border:2px solid var(--line);transition:border-color .2s ease}
        .tile:hover,.card:hover{border-color:#444}
        [data-label]{position:relative}
        [data-label]::before{content:attr(data-label);position:absolute;top:-.8em;left:10px;padding:0 6px;background:var(--bg);color:var(--muted);font-size:12px;line-height:1.5;font-weight:400;text-transform:lowercase;white-space:nowrap}
        .tiles{gap:16px;padding-top:6px}
        .tile{padding:18px 16px 14px}
        .tile .v{font-size:34px;font-weight:500;letter-spacing:-.04em;color:var(--title)}
        .tile .l{font-size:12px;color:var(--muted)}
        .tile .len{font-size:14px;font-weight:400;color:var(--accent-text);margin:0 0 6px}
        .tile.hero{background:var(--panel);color:var(--ink);border-color:var(--accent)}
        .tile.hero:hover{border-color:var(--accent)}
        .tile.hero::before{color:var(--accent-text)}
        .tile.hero .v{font-size:52px;color:var(--accent-text)}.tile.hero .l{color:var(--muted)}
        .editbtn{border-radius:0;border:1px solid var(--line);color:var(--muted);width:32px;height:32px}
        .editbtn:hover{background:var(--hover);border-color:var(--accent);color:var(--accent-text)}
        .editbtn:focus-visible{outline:1px solid var(--accent)}
        /* section titles (activity, obs...) sit in the border of the panel under them */
        section>h2,#activityPane>h2{display:inline-block;position:relative;z-index:1;margin:0 0 -.75em 10px;padding:0 6px;background:var(--bg);color:var(--muted);font-size:12px;font-weight:400;line-height:1.5;text-transform:lowercase}
        section,#activityPane{display:flex;flex-direction:column;align-items:flex-start}
        section>.card,#activityPane>.card,section.tiles{align-self:stretch}
        section.tiles{display:grid;align-items:stretch}
        h2{color:var(--title);font-size:16px;font-weight:500}
        .card h2{color:var(--accent-text)}
        .row{border-bottom:1px solid var(--line)}
        .row .t{font-weight:500}.row .h{color:var(--muted);font-size:12px}
        /* buttons and fields */
        button.b{min-height:34px;padding:4px 14px;border-radius:0;border:1px solid var(--line);background:transparent;color:var(--ink);font-weight:400;font-size:13px;text-transform:lowercase}
        button.b:hover{background:var(--hover);border-color:var(--accent);color:var(--title)}
        button.b.main{background:var(--accent);border-color:var(--accent);color:#fff}
        button.b.main:hover{background:#8443ff;border-color:#8443ff;color:#fff}
        button.b.danger{border-color:var(--line);color:var(--warn)}
        button.b.danger:hover{border-color:var(--warn);background:rgba(255,122,138,.08)}
        button.b:focus-visible{outline:1px solid var(--accent-text);outline-offset:2px}
        select,input[type=text],input[type=number]{min-height:34px;border-radius:0;border:1px solid var(--line);background:#0e0e0e;color:var(--ink);font-size:13px}
        select:focus,input:focus{outline:1px solid var(--accent);outline-offset:0;border-color:var(--accent)}
        select option{background:#0e0e0e;color:var(--ink)}
        .switch{width:46px;height:24px}
        .switch span{border-radius:0;background:var(--track);border:1px solid var(--line)}
        .switch span:after{top:3px;left:3px;width:16px;height:16px;border-radius:0;background:var(--muted)}
        .switch input:checked+span{background:var(--accent);border-color:var(--accent)}
        .switch input:checked+span:after{transform:translateX(22px);background:#fff}
        .switch input:focus-visible+span{outline:1px solid var(--accent-text);outline-offset:2px}
        .badge{border-radius:0;background:transparent;border:1px solid var(--warn);color:var(--warn);font-weight:400;font-size:11px;padding:0 5px}
        /* activity log, bars, paths, notices */
        .log{font:13px/1.6 "DM Mono",ui-monospace,monospace;color:var(--ink)}
        .log .err{color:var(--warn)}.log .warn{color:var(--yellow)}.log .ok{color:var(--ok)}.log .info{color:var(--blue)}.log .tre{color:var(--accent-text)}.log .mut{color:var(--muted)}
        .bar{height:6px;border-radius:0;background:var(--track)}.bar i{background:var(--accent)}
        .path{border-radius:0;background:#0e0e0e;border:1px solid var(--line);color:var(--ink);font-family:"DM Mono",ui-monospace,monospace}
        .note{color:var(--muted)}
        .notice{border-left:4px solid var(--accent)}
        .notice.warning{border-left-color:var(--warn);background:var(--panel)}
        .notice .ni{border-radius:0;background:var(--accent);color:#fff;font-family:"DM Mono",ui-monospace,monospace}
        .notice.warning .ni{background:var(--warn);color:#141414}
        .notice .nclose{border-radius:0;color:var(--muted)}.notice .nclose:hover{background:var(--hover);color:var(--ink)}
        .mhist li{border-top:1px solid var(--line)}.mhist .mx{border-radius:0}
        .mweek span,.mhist span{color:var(--muted)}
        dialog{border-color:var(--accent);padding:18px 20px}
        dialog::backdrop{background:rgba(0,0,0,.7)}
        .dhead h2{color:var(--title);text-transform:lowercase}
        .dclose{border-radius:0;border:1px solid var(--line);color:var(--muted);width:34px;height:34px}
        .dclose:hover{border-color:var(--accent);color:var(--ink)}
        footer{border-top:1px dashed var(--line);color:var(--muted);font-size:12px}
        /* the window's own title bar and scrollbars */
        body.windowed .tbar{background:var(--bg)}
        .wctl button{color:var(--muted)}.wctl button:hover{background:var(--hover);color:var(--ink)}
        .wctl button:focus-visible{outline:1px solid var(--accent)}
        #scroll::-webkit-scrollbar-thumb,html::-webkit-scrollbar-thumb{background:#2e2e2e;border-radius:0;border:3px solid var(--bg)}
        #scroll::-webkit-scrollbar-thumb:hover,html::-webkit-scrollbar-thumb:hover{background:var(--accent)}
        .log::-webkit-scrollbar-thumb{background:#2e2e2e;border-radius:0;border:2px solid var(--panel)}
        ::selection{background:var(--accent);color:#fff}
        """;

    // The report (its own page, shown in the Report tab and saved as report.html). ":root:root:root" wins over the
    // report's light-mode colors (":root:not([data-theme=dark])"): the theme is dark only.
    private const string ReportCss = """
        :root:root:root{--bg:#141414;--ink:#d4d4d4;--ink2:#e8e8e8;--muted:#9a9a9a;--title:#e8e8e8;--card:#141414;--cink:#d4d4d4;--cmuted:#9a9a9a;--line:#2e2e2e;--track:#1f1f1f;--gold:#7227fe;--star:#a373fe;--team:#7dcfa0;--warn:#ff7a8a;--warnbg:rgba(255,122,138,.08);--accent:#7227fe;--accent-text:#a373fe;--hover:#1c1c1c;--yellow:#e5c07b;--blue:#79c0ff;color-scheme:dark}
        body{font:400 14px/1.6 "DM Mono",ui-monospace,"Cascadia Mono",Consolas,monospace;letter-spacing:-.02em;-webkit-font-smoothing:antialiased}
        .pirate,.num,.tag,.vchip,.boost,.exper,.cdbox .cd,.pager button,.infotip,.gotbadge,.chances2 .gotbadge,.ctable .gotbadge,.info{font-family:"DM Mono",ui-monospace,"Cascadia Mono",Consolas,monospace!important;font-stretch:normal}
        header{border-bottom:2px solid var(--line)}
        h1{font-size:24px;font-weight:500;text-transform:lowercase}h1::before{content:"> ";color:var(--accent-text)}
        h2{font-size:16px;font-weight:500;color:var(--title);text-transform:lowercase}
        h2::before{content:"# ";color:var(--accent-text)}
        .fold .head h2::before{content:none}
        .tile,.card,.hcard,.odds,.notice,.thour,.loading,.prize{border-radius:0;background:var(--card);color:var(--ink);border:2px solid var(--line)}
        .tile .v,.odds .v,.hval .big{font-weight:500;letter-spacing:-.04em;color:var(--title)}
        .tile .l,.tile .s,.odds .l,.odds .s,.hcard .s{color:var(--muted)}
        .tile.hero{background:var(--card);color:var(--ink);border-color:var(--accent)}
        .tile.hero .k{color:var(--accent-text);letter-spacing:0;text-transform:lowercase}
        .tile.hero .v{color:var(--accent-text);font-weight:500}.tile.hero .l{color:var(--muted)}
        .editbtn{border-radius:0;border:1px solid var(--line);color:var(--muted)}
        .editbtn:hover{background:var(--hover);border-color:var(--accent);color:var(--accent-text)}
        th{letter-spacing:0;text-transform:lowercase;color:var(--muted);font-weight:400}
        td.n,.ctable td.n{font-weight:500}
        .hname .k,.odds .k,.cdbox .cdl{letter-spacing:0;text-transform:lowercase;color:var(--muted)}
        .hcard.got,.odds.got,.prize.got{border-color:var(--team)}.hcard.got{box-shadow:inset 4px 0 0 var(--team)}
        .hcard.boosted,.odds.boosted{border-color:var(--yellow);box-shadow:inset 4px 0 0 var(--yellow)}
        tr.boosted td:first-child{box-shadow:inset 4px 0 0 var(--yellow)}
        .boost{border-radius:0;background:transparent;border:1px solid var(--yellow);color:var(--yellow)}.boostv{color:var(--yellow)}
        .tag,.vchip,.badge,.tsw .badge,.exper,.gotbadge,.chances2 .gotbadge,.ctable .gotbadge{border-radius:0!important}
        .tag{letter-spacing:0;text-transform:lowercase;font-weight:400}
        .tag.weekly{background:transparent;border:1px solid var(--blue);color:var(--blue)}
        .tag.season{background:var(--accent);color:#fff}
        .chances2 .gotbadge,.ctable .gotbadge{background:transparent;border:1px solid var(--team);color:var(--team)}
        .vchip{font-weight:400}
        .vchip.vunlikely{background:transparent;border:1px solid var(--line);color:var(--muted)}
        .vchip.unlikely{background:transparent;border:1px solid #5c4d2e;color:var(--yellow)}
        .vchip.possible{background:transparent;border:1px solid var(--yellow);color:var(--yellow)}
        .vchip.likely,.vchip.vlikely{background:transparent;border:1px solid var(--team);color:var(--team)}
        .vchip.certain{background:var(--team);color:#141414}
        .cbar,.cbar i,.meter,.meter i,.pbar,.cthumb,.thumb,.prize .pimg{border-radius:0}
        .cbar i.vunlikely,.cbar i.unlikely{background:#5c4d2e}.cbar i.possible{background:var(--yellow)}
        .cbar i.likely,.cbar i.vlikely,.cbar i.certain{background:var(--team)}.cbar i.gold,.meter.wide i,.pbar i{background:var(--accent)}
        .cd.soon{color:var(--yellow)}
        .gold,.wk.now .wt{color:var(--accent-text)}
        .star{color:var(--accent-text)}
        .bar{background:var(--accent);border-radius:0}.bar.top{background:var(--accent-text)}.bar.zero{background:var(--line)}
        .tip,.infotip{border-radius:0;background:#0e0e0e;color:var(--ink);border:1px solid var(--line)}
        .axis{border-top:1px dashed var(--line);color:var(--muted)}
        .tsw .trk{border-radius:0;background:var(--track);border:1px solid var(--line)}
        .tsw .trk:after{border-radius:0;background:var(--muted)}
        .tsw input:checked+.trk{background:var(--accent);border-color:var(--accent)}.tsw input:checked+.trk:after{background:#fff}
        .tsw .badge,.exper{background:transparent;border:1px solid var(--warn);color:var(--warn);font-weight:400}
        .info{border-radius:0;border-color:var(--muted);color:var(--muted);font-style:normal}
        .info:hover,.info:focus,h2 .info{border-color:var(--accent-text);color:var(--accent-text)}
        .flag{border-radius:0;background:rgba(255,122,138,.06);color:var(--ink);border:1px solid var(--warn)}
        .notice,.thour{border-left:4px solid var(--accent)}
        .notice.warning,.thour.live{border-left-color:var(--warn);background:var(--card)}
        .pager button{border-radius:0;border:1px solid var(--line);color:var(--ink);font-weight:400;text-transform:lowercase}
        .pager button:hover{background:var(--hover);border-color:var(--accent)}
        .spin{border-color:var(--line);border-top-color:var(--accent)}
        .prize input{accent-color:var(--accent)}
        .cmore a{color:var(--accent-text)}
        footer{border-top:1px dashed var(--line);color:var(--muted)}
        .foldbtn:focus-visible{outline:1px solid var(--accent-text);border-radius:0}
        ::selection{background:var(--accent);color:#fff}
        """;

    private static readonly string Fonts = LoadFonts();

    /// <summary>The theme's styles, its font included (put after the page's own styles).</summary>
    public static string Style => Fonts + Css;

    /// <summary>The theme's styles for the report (put after the report's own styles).</summary>
    public static string ReportStyle => Fonts + ReportCss;

    private static string LoadFonts()
    {
        var css = "";
        foreach (var weight in new[] { 400, 500 })
        {
            try
            {
                using var s = typeof(TextTheme).Assembly.GetManifestResourceStream($"DMMono-{weight}.woff2");
                if (s == null)
                {
                    continue;
                }
                using var ms = new MemoryStream();
                s.CopyTo(ms);
                css += "@font-face{font-family:'DM Mono';font-weight:" + weight + ";src:url(data:font/woff2;base64," + Convert.ToBase64String(ms.ToArray()) + ") format('woff2');font-display:swap}";
            }
            catch
            {
                // no font: the monospace fonts of the system are used
            }
        }
        return css;
    }
}
