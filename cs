﻿//以下内容均引自网上,供个人使用！若有侵权和问题,请联系QQ:3036641846//备用爬虫程序
//"spider":"https://out.zxglife.top/down.php/7c7281a78781bd352dfe9ca3e3293999.jar",
//"spider": "https://fs-im-kefu.7moor-fs1.com/29397395/4d2c3f00-7d4c-11e5-af15-41bf63ae4ea0/1706264384526/fan.txt;md5;5543dae038ce2248e7759e9cbca295b9",
//"spider":"https://gitee.com/hnkfmh/jsjar/raw/master/天微.jar",
//数据接口说明：{"key":"key_〔资源名称〕","name":"『资源名称","type":0,"api":"csp_〔jar内文件名称〕","searchable":1,"quickSearch":1,"filterable":0,"jar":"〔jar文件地址〕","ext":"〔txt json文件地址〕","playUrl":"〔播放解析地址〕","categories":["〔自定义官源资源列表〕","〔自定义官源资源列表〕"] },
{"spider":"https://raw.githubusercontent.com/lzhmh/jsjar/main/天微.jar",

//---------------以下复制---------2uni--github-----------
  "lives":[ {"name":"UH📺G","type":0,"url":"https://ghproxy.net/https://raw.githubusercontent.com/lzhmh/uniwb/main/uni.txt","epg":"https://epg.112114.xyz/?ch={name}&date={date}","logo":"https://ghproxy.net/https://raw.githubusercontent.com/lzhmh/tvlogo/main/{name}.png"},
  {"name":"UH📺R","type":0,"url":"https://raw.githubusercontent.com/lzhmh/uniwb/main/uni.txt","epg":"https://epg.112114.xyz/?ch={name}&date={date}","logo":"https://raw.githubusercontent.com/lzhmh/tvlogo/main/{name}.png"},
  {"name":"UH📺J", "type":0,"url":"https://cdn.jsdelivr.net/gh/lzhmh/uniwb@main/uni.txt","epg": "https://epg.112114.xyz/?ch={name}&date={date}","logo":"https://cdn.jsdelivr.net/gh/lzhmh/tvlogo@main/{name}.png"}],
"sites":[{"key":"csp_DouDou","name":"豆瓣UHV53","type":3,"api":"csp_DouDou","searchable":0,"quickSearch":0,"filterable":1},
//--------以上复制-------20261220---------------------
{ "key": "商店", "name": "商店", "type": 3, "api": "csp_Market", "searchable": 0, "changeable": 0, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/json/market.json" }
{ "key": "泥巴", "name": "泥巴", "type": 3, "api": "csp_NiNi", "searchable": 1, "changeable": 1 }
{ "key": "星星", "name": "星星", "type": 3, "api": "csp_Star", "searchable": 1, "changeable": 1 }
{ "key": "玩偶", "name": "玩偶", "type": 3, "api": "csp_Wogg", "searchable": 1, "changeable": 0, "ext": { "token": "影視天下第一", "filter": "./json/wogg.json" } }
{ "key": "賤賤", "name": "賤賤", "type": 3, "api": "csp_Jianpian", "searchable": 1, "changeable": 1, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/json/jianpian.json" }
{ "key": "獨播", "name": "獨播", "type": 3, "api": "csp_XPathMacFilter", "searchable": 1, "changeable": 1, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/json/duboku.json" }
{ "key": "豆瓣", "name": "豆瓣", "type": 3, "api": "csp_Douban", "searchable": 0, "changeable": 1, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/json/douban.json" }
{ "key": "新6V", "name": "新6V", "type": 3, "api": "csp_Xb6v", "searchable": 1, "changeable": 0, "timeout": 60 }
{ "key": "異界", "name": "異界", "type": 3, "api": "csp_Ysj", "searchable": 1, "changeable": 1 }
{ "key": "bili_open", "name": "哔哩貓", "type": 3, "api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/cat/js/bili_open.js", "searchable": 1, "changeable": 0, "ext": { "categories": "短剧#沙雕动画#沙雕穿越#沙雕", "cookie": "" } }
{ "key": "酷狗", "name": "酷狗", "type": 3, "api": "csp_Kugou", "searchable": 0, "changeable": 0 }
{ "key": "本地", "name": "本地", "type": 3, "api": "csp_Local", "searchable": 0, "changeable": 0 }
{ "key": "AList", "name": "AList", "type": 3, "api": "csp_AList", "searchable": 1, "changeable": 0, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/json/alist.json" }
{ "key": "WebDAV", "name": "WebDAV", "type": 3, "api": "csp_WebDAV", "searchable": 0, "changeable": 0, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/json/webdav.json" }
{ "key": "JustLive", "name": "JustLive", "type": 3, "api": "csp_JustLive", "searchable": 1, "changeable": 0 }
{ "key": "七夜", "name": "七夜", "type": 3, "api": "csp_Dovx", "searchable": 1, "changeable": 0 }
{ "key": "易搜", "name": "易搜", "type": 3, "api": "csp_YiSo", "searchable": 1, "changeable": 0 }
{ "key": "雲搜", "name": "雲搜", "type": 3, "api": "csp_UpYun", "searchable": 1, "changeable": 0 }
{ "key": "盤搜", "name": "盤搜", "type": 3, "api": "csp_PanSou", "searchable": 1, "changeable": 0 }
{ "key": "紙條搜", "name": "紙條搜", "type": 3, "api": "csp_XiaoZhiTiao", "searchable": 1, "changeable": 0 }
{ "key": "盤搜索", "name": "盤搜索", "type": 3, "api": "csp_PanSearch", "searchable": 1, "changeable": 0 }
{ "key": "找資源", "name": "找資源", "type": 3, "api": "csp_Zhaozy", "searchable": 1, "changeable": 0, "ext": "影視天下第一$$$test2$$$test2" }
{ "key": "push_agent", "name": "推送", "type": 3, "api": "csp_Push", "searchable": 0, "changeable": 0, "timeout": 60 }
{"key":"csp_YGP","name":"预告片┃新片","type":3,"api":"csp_YGP","searchable":1,"quickSearch":1,"changeable":0}
{"key":"玩偶","name":"玩偶哥哥┃4K弹幕","type":3,"api":"csp_WoGG","searchable":1,"quickSearch":1,"changeable":0, "ext": {"Cloud-drive":"tvfan/Cloud-drive.txt","from":"4k|auto","siteUrl":"https://www.wogg.net/","danMu":"弹"}}
{"key":"lf_js_lf_live","name":"电视┃直播","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/lf_live_min.js","style":{ "type":"oval"},"searchable":1,"changeable":0,"quickSearch":1,"filterable":1,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/lf_live.txt"}
{"key":"926看球","name":"926┃看球","type":3,"api":"csp_kanqiu926","searchable":0,"changeable":0,"style":{"type":"list"}}
{"key":"alllive","name":"一直播┃直播","type":3,"api":"csp_Alllive","playerType":2,"searchable":0,"quickSearch":0,"changeable":0}
{"key":"米搜","name":"米盘┃搜搜","type":3,"api":"csp_MIPanSo","searchable":1,"quickSearch":1,"changeable":0,"ext": {"Cloud-drive":"tvfan/Cloud-drive.txt","from":"4k|auto"}}
{"key":"抠搜","name":"抠抠┃搜搜","type":3,"api":"csp_KkSs","searchable":1,"quickSearch":1,"changeable":0,"ext": {"Cloud-drive":"tvfan/Cloud-drive.txt","from":"4k|auto"}}
{"key":"Lib","name": "立播┃秒播","type": 3,"api": "csp_Libvio","searchable": 1,"quickSearch": 1,"changeable":1,"ext": {"Cloud-drive":"tvfan/Cloud-drive.txt","from":"4k|auto"}}
{"key":"文采","name":"文采┃秒播","type":3,"api":"csp_Jpys","playerType":2,"searchable":1,"quickSearch":1,"changeable":1}
{"key":"糯米","name":"糯米┃秒播","type":3,"api":"csp_Nmyswv","searchable":1,"quickSearch":1,"changeable":1}
{"key":"zxzj","name":"在线┃秒播","type":3,"api":"csp_Zxzj","timeout":15,"searchable":1,"quickSearch":1,"changeable":1,"ext":"https://www.zxzjhd.com/"}
{"key":"比特","name":"比特┃秒播","type":3,"api":"csp_Bttwoo","searchable":1,"quickSearch":1,"changeable":1}
{"key":"苹果","name":"苹果┃不卡","type":3,"api":"csp_LiteApple","searchable":1,"quickSearch":1,"changeable":1}
{"key":"厂长","name":"厂长┃不卡","type":3,"api":"csp_NewCz","playerType":2,"searchable":1,"quickSearch":1,"changeable":1,"ext": "https://www.czzy77.com/"}
{"key":"木星","name":"木星┃多线","type":3,"api":"csp_AppSx","searchable":1,"quickSearch":1,"changeable":1,"ext":"FbjDcUxPqpfNr0QF4QvE6sExbctTGI9OTT9b/fj1hQEfFo3ZpT7IjxyVo6ytU3boJSbS02op2WA9SGNlCJpscUJASIjSk1eTbWgFj3BY0O58XL66c3hoMFG1cCcjgoux+ibEY4c2WZ85pgVQ9BW3RV1NZ7a2+xJHJdcafyUM"}
{"key":"速播","name":"速播┃多线","type":3,"api":"csp_AppSx","searchable":1,"quickSearch":1,"changeable":1,"ext":"FbjDcUxPqpfNr0QF4QvEpcoxb5sQXd8GDXUTvbqvx0peQcuZ7GvQ0UGD/a2mS238cHqYkiBgwCduCiYrTZJtbwdDUt/L2w/LOWADxikKl6I8Cqz6OD9lIxS2anA6ytO6"}
{"key":"热播","name":"热播┃多线","type":3,"api":"csp_AppTT","playerType":2,"searchable":1,"quickSearch":1,"changeable":1,"ext":"AO7TcBkd8I/B5wQc4Qma+pU="}
{"key":"南瓜","name":"南瓜┃多线","type":3,"api":"csp_NanGua","playerType":2,"searchable":1,"quickSearch":1,"changeable":1}
{"key":"萌米","name":"萌米┃多线","type":3,"api":"csp_AppTT","playerType":2,"searchable":1,"quickSearch":1,"changeable":1,"ext":"AO7TcBkd8Iifux0Y8Qze6tVlMg=="}
{"key":"欢视","name":"欢视┃多线","type":3,"api":"csp_AppTT","playerType":2,"searchable":1,"quickSearch":1,"changeable":1,"ext":"AO7TcBkd8IPB+BwH4Qma+opv"}
{"key":"可可","name":"可可┃多线","type":3,"api":"csp_Kekys","playerType":2,"searchable":1,"quickSearch":1,"changeable":1}
{"key":"Auete","name":"奥特┃无广","type": 3,"api":"csp_Auete","timeout":15,"searchable":1,"quickSearch":1,"changeable":1,"ext":"https://auete.com/"}
{"key":"短剧","name":"上头┃短剧","type":3,"api":"csp_Djtt","searchable":1,"quickSearch":1,"changeable":1}
{"key":"Anime1","name":"日本┃动漫","type": 3,"api": "csp_Anime1","searchable": 1,"quickSearch": 1,"changeable":1}
{"key":"Sso","name":"盘他┃三盘","type":3,"api":"csp_PanSso","searchable":1,"quickSearch":1,"changeable":0,"ext": {"Cloud-drive":"tvfan/Cloud-drive.txt","from":"4k|auto"}}
{"key":"夸搜","name":"夸搜┃狸夸","type":3,"api":"csp_PanSearch","searchable":1,"quickSearch":1,"changeable":0,"ext": {"pan":"quark","Cloud-drive":"tvfan/Cloud-drive.txt","from":"4k|auto"}}
{"key":"YiSo","name":"易搜┃阿狸","type":3,"api":"csp_YiSo","searchable":1,"quickSearch":1,"changeable":0,"ext": {"Cloud-drive":"tvfan/Cloud-drive.txt","from":"4k|auto"}}
{"key":"PanSearch","name":"盘Se┃阿狸","type":3,"api":"csp_PanSearch","searchable":1,"quickSearch":1,"changeable":0,"ext": {"Cloud-drive":"tvfan/Cloud-drive.txt","from":"4k|auto"}}
{"key":"push_agent","name":"手机┃推送","type":3,"api":"csp_Push","searchable":0,"quickSearch":0,"ext": {"Cloud-drive":"tvfan/Cloud-drive.txt","from":"4k|auto"}}
{"key":"drpy_js_360影视","name":"官源┃360[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/360%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_奇珍异兽","name":"官源┃爱奇艺[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%A5%87%E7%8F%8D%E5%BC%82%E5%85%BD.js"}
{"key":"drpy_js_百忙无果","name":"官源┃芒果[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%99%BE%E5%BF%99%E6%97%A0%E6%9E%9C.js"}
{"key":"drpy_js_腾云驾雾","name":"官源┃腾讯[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E8%85%BE%E4%BA%91%E9%A9%BE%E9%9B%BE.js"}
{"key":"drpy_js_菜狗","name":"官源┃搜狗[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E8%8F%9C%E7%8B%97.js"}
{"key":"drpy_js_优酷","name":"官源┃优酷[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E4%BC%98%E9%85%B7.js"}
{"key":"drpy_js_我的哔哩","name":"弹幕┃我的哔哩[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","style":{"type":"rect","ratio":1.597},"changeable":0,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E6%88%91%E7%9A%84%E5%93%94%E5%93%A9.js"}
{"key":"drpy_js_哔哩直播","name":"弹幕┃哔哩直播[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","style":{"type":"rect","ratio":1.597},"changeable":0,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%93%94%E5%93%A9%E7%9B%B4%E6%92%AD.js"}
{"key":"drpy_js_JustLive","name":"直播┃JustLive[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","style":{"type":"rect","ratio":1.597},"changeable":0,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/JustLive.js"}
{"key":"drpy_js_斗鱼直播","name":"直播┃斗鱼[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","style":{"type":"rect","ratio":1.597},"changeable":0,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E6%96%97%E9%B1%BC%E7%9B%B4%E6%92%AD.js"}
{"key":"drpy_js_虎牙直播","name":"直播┃虎牙[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","style":{"type":"rect","ratio":1.597},"changeable":0,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E8%99%8E%E7%89%99%E7%9B%B4%E6%92%AD.js"}
{"key":"drpy_js_童趣","name":"少儿┃童趣[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","changeable":0,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%AB%A5%E8%B6%A3.js"}
{"key":"drpy_js_兔小贝","name":"少儿┃兔小贝[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","changeable":0,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%85%94%E5%B0%8F%E8%B4%9D.js"}
{"key":"drpy_js_AnFuns","name":"动漫┃AnFuns[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/AnFuns.js"}
{"key":"drpy_js_NT动漫","name":"动漫┃NT动漫[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/NT%E5%8A%A8%E6%BC%AB.js"}
{"key":"drpy_js_NyaFun","name":"动漫┃NyaFun[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/NyaFun.js"}
{"key":"drpy_js_i275听书","name":"听书┃i275听书[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","changeable":0,"style":{"type":"rect","ratio":1},"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/i275%E5%90%AC%E4%B9%A6.js"}
{"key":"drpy_js_爱上你听书网","name":"听书┃爱上你听书[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","changeable":0,"style":{"type":"rect","ratio":1},"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%88%B1%E4%B8%8A%E4%BD%A0%E5%90%AC%E4%B9%A6%E7%BD%91.js"}
{"key":"drpy_js_博看听书","name":"听书┃博看听书[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","changeable":0,"style":{"type":"rect","ratio":1},"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%8D%9A%E7%9C%8B%E5%90%AC%E4%B9%A6.js"}
{"key":"有声小说js","name":"听书┃有声小说[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E6%9C%89%E5%A3%B0%E5%B0%8F%E8%AF%B4%E5%90%A7.js","style":{"type":"rect","ratio":1},"searchable": 0,"quickSearch": 0,"changeable":0}
{"key":"drpy_js_评书随身听","name":"评书┃评书随身听[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","changeable":0,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E8%AF%84%E4%B9%A6%E9%9A%8F%E8%BA%AB%E5%90%AC.js"}
{"key":"drpy_js_相声随身听","name":"相声┃相声随身听[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","changeable":0,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%9B%B8%E5%A3%B0%E9%9A%8F%E8%BA%AB%E5%90%AC.js"}
{"key":"drpy_js_好趣网","name":"电视┃好趣网[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","changeable":0,"style":{ "type":"oval", "ratio":1.1 },"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%A5%BD%E8%B6%A3%E7%BD%91.js"}
{"key":"drpy_js_广播迷FM","name":"广播┃广播迷FM[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","changeable":0,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%B9%BF%E6%92%AD%E8%BF%B7FM.js"}
{"key":"drpy_js_蜻蜓FM","name":"广播┃蜻蜓FM[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","changeable":0,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E8%9C%BB%E8%9C%93FM.js"}
{"key":"drpy_js_DJ音乐","name":"音频┃DJ音乐[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","changeable":0,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/DJ%E9%9F%B3%E4%B9%90.js"}
{"key":"drpy_js_短视频","name":"聚合┃短视频[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","changeable":0,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%9F%AD%E8%A7%86%E9%A2%91.js"}
{"key":"drpy_js_酷6网","name":"聚合┃酷6网[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","changeable":0,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E9%85%B76%E7%BD%91.js"}
{"key":"drpy_js_网易公版影像","name":"聚合┃网易公版[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","changeable":0,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%BD%91%E6%98%93%E5%85%AC%E7%89%88%E5%BD%B1%E5%83%8F.js"}
{"key":"drpy_js_酷奇MV","name":"MV┃酷奇[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","changeable":0,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E9%85%B7%E5%A5%87MV.js"}
{"key":"bb","name":"配置接口完全免费","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/drpy.js"}
{"key":"fan","name":"导航 www.饭太硬.com","type":3,"api":"csp_XPath","searchable":1,"quickSearch":0,"changeable":0}
{"key":"drpy_js_磁力熊搜索","name":"搜索 | 磁力熊[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","indexs":1,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/cilixiong.js","searchable":0,"quickSearch":0,"changeable":1}
{"key":"lf_js_search","name":"搜索 | 路飞[js]","type":3,"searchable":0,"changeable":1,"quickSearch":0,"filterable":0,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/lf_search3_min.js"}
{"key":"drpy_js_荐片","name":"影视 | 荐片[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","searchable":1,"quickSearch":1,"changeable":1,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E8%8D%90%E7%89%87.js", "timeout":30}
{"key":"lf_js_p2p","name":"路飞 | 磁力[js]","type":3,"searchable":1,"changeable":1,"quickSearch":1,"filterable":1,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/lf_p2p2_min.js","timeout":30}
{"key":"TGYunPanLocal","name":"搜索 | TG[jar]","type":3,"api":"csp_TGYunPanLocal","timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$https://t.me/$$$hao115,guaguale115,dianyingshare,XiangxiuNB,yunpanpan,kuakeyun,zaihuayun,Quark_Movies,alyp_4K_Movies,vip115hot,yunpanshare,ucwangpan,Quark_Share_Channel,Aliyundrive_Share_Channel,shareAliyun,ikiviyyp,wanwansubchat,wangpanziyuan2021,alyp_1,quanziyuanshe$$$socks5://127.0.0.1:10172$$$1"}
{"key":"Youtube","name":"视频 | Youtube[jar]","type":3,"api": "csp_Youtube","searchable": 1,"quickSearch": 0,"changeable": 0,"ext":{"token":"./lib/token.json","json":"./json/youtube.json","type":"直播#新闻#剧集#电影#综艺#纪录片#音乐#体育#动物#风光#放松#4K#HDR#movie#music#documentary#bbc documentary#national geographic documentary","proxy":"socks5://127.0.0.1:10172","keywords":"排行榜,HOT,TRENDS,热门话题,热门趋势,热门综艺,热门电影,热门电视剧,小姐姐","codecs":"","danmu":true},"style": {"type": "rect","ratio": 1.77}}
{"key":"配置中心","name":"配置 | 中心[jar]","type":3,"api":"csp_Config","searchable":0,"changeable":0,"style":{"type":"rect","ratio":1.5},"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json"}
{"key": "Iktv","name": "MV | KTV[jar]","type": 3,"api": "csp_Iktv","searchable": 1,"changeable": 0}
{"key": "Yinyuetai","name": "MV | 音悦台[jar]","type": 3,"api": "csp_Yinyuetai","searchable": 1,"changeable": 0}
{"key":"AliShareEBook","name":"书籍 | 分享[jar]","type":3,"api":"csp_AliShare","searchable":1,"quickSearch":0, "changeable":0, "filterable":0, "timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$./json/alishare.ebook.txt$$$db$$$1","style":{"type":"list"}}
{"key":"荐片弹幕版","name":"弹幕 | 荐片[jar]","type":3,"api":"csp_Jianpian","searchable":1,"quickSearch":1,"filterable":1,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/json/jianpian.json$$$1", "timeout":60}
{"key":"Bdys_spider","name":"弹幕 | 哔滴[jar]","api":"csp_Bdys01","type":3,"filterable":1,"quickSearch":1,"searchable":1,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$https://www.bdys03.com/$$$null$$$1","timeout":30}
{"key":"NanGua","name":"弹幕 | 南瓜[jar]","type":3,"api":"csp_NanGua","searchable":1,"changeable":1,"ext":"null$$$1"}
{"key":"PushShare","name":"弹幕 | 资源分享[jar]","type":3, "api":"csp_PushShare","searchable":1,"quickSearch":1, "changeable":1, "filterable":0, "timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$./json/pushshare.txt$$$db$$$1","style": {"type": "list"}}
{"key":"PikPakShare","name":"弹幕 | PikPak分享[jar]","type":3,"api":"csp_PikPakShare","searchable":1,"quickSearch":1, "changeable":1, "filterable":0, "timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$./json/pikpakclass.json$$$./json/pikpakclass.json.db.gz"}
{"key":"AliShare","name":"弹幕 | 影视分享[jar]","type":3,"api":"csp_AliShare","searchable":1,"quickSearch":1, "changeable":1, "filterable":0, "timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$./json/alishare.txt$$$db$$$1"}
{"key":"ThunderShare","name":"弹幕 | 迅雷分享[jar]","type":3,"api":"csp_ThunderShare","searchable":1,"quickSearch":1, "changeable":1, "filterable":0, "timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$./json/thundershare.txt"}
{"key":"QuarkShare","name":"弹幕 | 夸克分享[jar]","type":3,"api":"csp_QuarkShare","searchable":1,"quickSearch":1, "changeable":1, "filterable":0, "timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$./json/quarkshare.txt"}
{"key":"115Share","name":"弹幕 | 115分享[jar]","type":3,"api":"csp_P115Share","searchable":1,"quickSearch":0, "changeable":0, "filterable":0, "timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$./json/115share.txt$$$db$$$1","style": {"type": "list","ratio": 1.1}}
{"key":"UCShare","name":"弹幕 | UC分享[jar]","type":3,"api":"csp_UCShare","searchable":1,"quickSearch":0, "changeable":0, "filterable":0, "timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$./json/ucshare.txt$$$db$$$1","style": {"type": "list","ratio": 1.1}}
{"key":"SambaShare","name":"弹幕 | Samba分享[jar]","type":3,"api":"csp_SambaShare","searchable":0,"quickSearch":0, "changeable":0, "filterable":0, "timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$./json/sambashare.txt"}
{"key":"Wogg","name":"弹幕 | 玩偶[jar]","type":3,"api":"csp_Wogg","quickSearch":1, "changeable":1, "filterable":1, "timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$https://www.wogg.net/$$$null$$$1$$$./wogg.json"}
{"key":"Wobg","name":"弹幕 | 表哥[jar]","type":3,"api":"csp_Wobg","quickSearch":1, "changeable":1, "filterable":1, "timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$https://wobge.run.goorm.io$$$null$$$1$$$./wogg.json"}
{"key":"yydsys","name":"弹幕 | 老哥[jar]","type":3,"api":"csp_Wobg","quickSearch":1, "changeable":1, "filterable":1, "timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$https://tv.yydsys.top/$$$null$$$1$$$./wogg.json"}
{"key":"蜡笔网盘","name":"弹幕 | 蜡笔[jar]","type":3,"api":"csp_Wobg","quickSearch":1, "changeable":1, "filterable":1, "timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$https://duopan.fun/$$$noproxy$$$1$$$./json/wogg.json$$$LABI"}
{"key":"Mogg","name":"网盘 | 木偶哥哥[jar]","type":3,"api":"csp_Wobg","quickSearch":1, "changeable":1, "filterable":1, "timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$http://mogg.top/$$$noproxy$$$1$$$./lib/wogg.json$$$MOGG"}
{"key": "土豆","name": "网盘 | 土豆[jar]","type": 3,"api": "csp_Wobg","searchable": 1,"filterable": 0,"changeable": 1, "timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$https://tudou.lvdoui.top/$$$proxy$$$1$$$./lib/wog.json$$$TUDOU"}
{"key": "小米网盘","name": "网盘 | 小米[jar]","type": 3,"api": "csp_Wobg","quickSearch": 1,"changeable": 1,"filterable": 1,"timeout": 60,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$https://mihdr.top/$$$noproxy$$$1$$$./lib/wogg.json$$$XIAOMI"}
{"key":"Xinshijue","name":"弹幕 | 新视觉[jar]","type":3,"api":"csp_Xinshijue","quickSearch":1, "changeable":1, "filterable":1, "timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$https://www.80yy3.com/$$$1$$$./lib/wogg.json"}
{"key":"Moli","name":"弹幕 | HDmoli[jar]","type":3,"api":"csp_Moli","quickSearch":1, "changeable":1, "filterable":1, "timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$https://www.hdmoli.pro/$$$null$$$1$$$./json/moli.json"}
{"key":"Bt0","name":"弹幕 | 不太灵[jar]","type":3,"api":"csp_Bt0","quickSearch":1, "changeable":1, "filterable":1, "timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$null$$$null$$$1"}
{"key":"ddys","name":"弹幕 | 低端[jar]","type":3,"api":"csp_Ddys","quickSearch":1, "changeable":1, "filterable":1, "timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$https://ddys.pro/$$$proxy$$$1$$$"}
{"key":"美剧迷","name":"弹幕 | 美剧迷[jar]","type":3,"api":"csp_Meijumi", "quickSearch":1, "changeable":1, "filterable":1, "timeout":30,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$https://www.meijumi.xyz/$$$null$$$1"}
{"key":"Ppxzy","name":"弹幕 | 皮皮虾[jar]","type":3,"api":"csp_Ppxzy", "quickSearch":1, "changeable":1, "filterable":1, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$https://ppxzy.net/$$$null", "timeout":30}
{"key":"新6V","name":"弹幕 | 新6V[jar]","type":3,"api":"csp_Xb6v","searchable":1,"changeable":1,"timeout":60,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$https://www.66ss.org$$$1"}
{"key":"4KHDR","name":"弹幕 | 4KHDR[jar]","type":3,"api":"csp_FourKHDR","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$http://127.0.0.1:9978/file/TV/4khdr.txt","quickSearch":1,"changeable":1,"timeout":60}
{"key":"校长影视","name":"弹幕 | 校长[jar]","type":3,"api":"csp_XiaoZhang","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json","quickSearch":1,"changeable":1,"timeout":30}
{"key":"团长资源","name":"弹幕 | 团长[jar]","type":3,"api":"csp_TZFile","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json", "quickSearch":1, "changeable":1, "timeout":30}
{"key":"Hdhive","name":"弹幕 | 影巢[jar]","type":3,"api":"csp_Hdh","quickSearch":1, "changeable":1, "filterable":1, "timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$https://hdhive.online$$$noproxy$$$1$$$http://127.0.0.1:9978/file/TV/hdhive.txt"}
{"key":"Panta","name":"弹幕 | 盘Ta[jar]","type":3,"api":"csp_Panta","quickSearch":1, "changeable":1, "filterable":1, "timeout":30, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$https://www.91panta.cn/$$$null$$$1"}
{"key":"YunPan","name":"弹幕 | 云盘[jar]","type":3,"api":"csp_YunPan","timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$null$$$proxy$$$1"}
{"key":"Wo4k","name":"弹幕 | 玩偶4k[jar]","type":3,"api":"csp_Wo4k","quickSearch":1, "changeable":1, "filterable":1, "timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$https://www.wo4k.com/$$$proxy$$$1$$$./wogg.json"}
{"key":"Xpanpan","name":"弹幕 | 小盘盘[jar]","type":3,"api":"csp_Xpanpan","quickSearch":1, "changeable":1, "filterable":1, "timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$https://xpanpan.site$$$null$$$1"}
{"key":"Gaoqing","name":"弹幕 | 高清网[jar]","type":3,"api":"csp_Gaoqing","quickSearch":1, "changeable":1, "filterable":1, "timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$https://gaoqing.la/$$$proxy$$$1"}
{"key":"音范丝","name":"弹幕 | 音范丝[jar]","type":3,"api":"csp_Gaoqing","quickSearch":1, "changeable":1, "filterable":1, "timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$https://www.yinfans.me/$$$proxy$$$1"}
{"key":"TGYunPan","name":"网盘 | TG搜索[jar]","type":3,"api":"csp_TGYunPan","timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$http://144.126.217.226:8000/$$$hao115,Aliyundrive_Share_Channel,kuakeyun$$$noproxy$$$1"}
{"key":"YingSo","name":"磁力 | 影搜[jar]","type":3,"api":"csp_YingSo","timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$1"}
{"key":"盘友圈","name":"网盘 | 盘友圈","type":3,"api":"csp_Panyq","timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json"}
{"key":"88Pan","name":"网盘 | 88网盘[jar]","type":3,"api":"csp_EightEight","timeout":30, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$https://662688.xyz"}
{"key":"PikaSo","name":"网盘 | 皮卡搜[jar]","type":3,"api":"csp_PikaSo","quickSearch":1, "changeable":1, "filterable":1, "timeout":30, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$https://www.pikaso.top/$$$null"}
{"key":"csp_HunHePan","name":"网盘 | 混合盘[jar]","type":3,"api":"csp_HunHePan","searchable":1,"quickSearch":1, "changeable":1, "filterable":0, "timeout":60, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$null$$$1"}
{"key":"秒搜","name":"网盘 | 秒搜[jar]","type":3,"api":"csp_MiaoSou","timeout":30, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json"}
{"key":"Libvio","name":"网盘 | LIBVIO[jar]","type":3,"api":"csp_Libvio","quickSearch":1, "changeable":1, "filterable":1, "timeout":30, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$https://www.libvio.fun$$$null"}
{"key":"DaPanSo","name":"网盘 | 大盘搜[jar]","type":3,"api":"csp_DaPanSo","quickSearch":1, "changeable":1, "filterable":1, "timeout":30, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$https://dapanso.com$$$null"}
{"key":"Qianfan","name":"网盘 | 千帆[jar]","type":3,"api":"csp_Qianfan","quickSearch":1, "changeable":1, "filterable":1, "timeout":30, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json$$$https://pan.qianfan.app$$$null$$$QianFanID="}
{"key":"YunSo","name":"网盘 | 小云[jar]","type":3,"api":"csp_YunSo","quickSearch":1, "changeable":1, "filterable":1, "timeout":30, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json"}
{"key":"YunPanOne","name":"网盘 | 云盘[jar]","type":3,"api":"csp_YunPanOne","quickSearch":1, "changeable":1, "filterable":1, "timeout":30, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json"}
{"key":"Gitcafe", "name": "阿里 | 纸条[jar]", "type": 3, "api": "csp_Gitcafe", "searchable": 1, "quickSearch": 1, "filterable": 0, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json", "timeout":30}
{"key":"小紙條", "name": "阿里 | 小紙條[jar]", "type": 3, "api": "csp_XiaoZhiTiao", "searchable": 1, "quickSearch": 1, "filterable": 0, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json", "timeout":30}
{"key":"七夜","name":"阿里 | 七夜[jar]","type":3,"api":"csp_Dovx","searchable":1,"changeable":0,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json", "timeout":30}
{"key":"盤搜索","name":"阿里 | 盤搜索[jar]","type":3,"api":"csp_PanSearch","searchable":1,"changeable":0,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json", "timeout":30}
{"key":"找資源","name":"阿里 | 找資源[jar]","type":3,"api":"csp_Zhaozy","searchable":1,"changeable":0,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json", "timeout":30}
{"key":"易搜","name":"阿里 | 易搜[jar]","type":3,"api":"csp_YiSo","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json", "timeout":30}
{"key":"盘搜","name":"阿里 | 盘搜[jar]","type":3,"api":"csp_PanSou","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json", "timeout":30}
{"key":"UP云搜","name":"阿里 | up云搜[jar]","type":3,"api":"csp_UpYun","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json", "timeout":30}
{"key":"Funletu","name":"夸克  | 趣盘搜[jar]","type":3,"api":"csp_Funletu","quickSearch":1, "changeable":1, "filterable":1, "timeout":30, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json"}
{"key":"QuarkPanso","name":"夸克 | 盘搜[jar]","type":3,"api":"csp_QuarkPanso","quickSearch":1, "changeable":1, "filterable":1, "timeout":30, "ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json"}
{"key":"drpy_js_酷云77","name":"影视 | 酷云77[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E9%85%B7%E4%BA%9177.js"}
{"key":"drpy_js_快看","name":"影视 | 快看[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%BF%AB%E7%9C%8B.js"}
{"key":"drpy_js_爱看","name":"影视 | 爱看[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%88%B1%E7%9C%8B.js"}
{"key":"drpy_js_低端","name":"影视 | 低端[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/ddys_d.js"}
{"key":"drpy_js_南瓜影视","name":"影视 | 南瓜影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%8D%97%E7%93%9C%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_Auete","name":"影视 | Auete[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/Auete.js"}
{"key":"drpy_js_cokemv","name":"影视 | cokemv[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/cokemv.js"}
{"key":"drpy_js_LIBVIO","name":"影视 | LIBVIO[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/LIBVIO.js"}
{"key":"drpy_js_voflix","name":"影视 | voflix[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/voflix.js"}
{"key":"drpy_js_两个BT","name":"影视 | 两个BT[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E4%B8%A4%E4%B8%AABT.js"}
{"key":"drpy_js_量子影视","name":"影视 | 量子影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E9%87%8F%E5%AD%90%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_农民","name":"影视 | 农民影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%86%9C%E6%B0%91%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_在线之家","name":"影视 | 在线之家[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%9C%A8%E7%BA%BF%E4%B9%8B%E5%AE%B6.js"}
{"key":"drpy_js_量子资源","name":"影视 | 量子资源[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E9%87%8F%E5%AD%90%E8%B5%84%E6%BA%90.js"}
{"key":"drpy_js_369影视","name":"影视 | 369影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/369%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_热播库","name":"影视 | 热播库[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%83%AD%E6%92%AD%E5%BA%93.js"}
{"key":"drpy_js_蛋蛋剧","name":"影视 | 蛋蛋剧[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E8%9B%8B%E8%9B%8B%E5%89%A7.js"}
{"key":"drpy_js_B站影视","name":"影视 | B站影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/B%E7%AB%99%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_凌云影视","name":"影视 | 凌云影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%87%8C%E4%BA%91%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_孜然影视","name":"影视 | 孜然影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%AD%9C%E7%84%B6%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_我爱跟剧","name":"影视 | 我爱跟剧[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E6%88%91%E7%88%B1%E8%B7%9F%E5%89%A7.js"}
{"key":"drpy_js_干饭影视","name":"影视 | 干饭影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%B9%B2%E9%A5%AD%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_秋霞影视","name":"影视 | 秋霞影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%A7%8B%E9%9C%9E%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_阿布影院","name":"影视 | 阿布影院[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E9%98%BF%E5%B8%83%E5%BD%B1%E9%99%A2.js"}
{"key":"drpy_js_电影先生","name":"影视 | 电影先生[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%94%B5%E5%BD%B1%E5%85%88%E7%94%9F.js"}
{"key":"drpy_js_落攻阁影视","name":"影视 | 落攻阁影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E8%90%BD%E6%94%BB%E9%98%81%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_69美剧","name":"影视 | 69美剧[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/69%E7%BE%8E%E5%89%A7.js"}
{"key":"drpy_js_兄弟影视","name":"影视 | 兄弟影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%85%84%E5%BC%9F%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_4k剧院","name":"影视 | 4k剧院[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/4k%E5%89%A7%E9%99%A2.js"}
{"key":"drpy_js_爱迪影视","name":"影视 | 爱迪影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%88%B1%E8%BF%AA%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_539影视","name":"影视 | 539影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/539%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_333影视","name":"影视 | 333影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/333%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_996影视","name":"影视 | 996影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/996%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_188影视","name":"影视 | 188影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/188%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_哔嘀影视","name":"影视 | 哔嘀影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%93%94%E5%98%80%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_7喜影院","name":"影视 | 7喜影院[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/7%E5%96%9C%E5%BD%B1%E9%99%A2.js"}
{"key":"drpy_js_18哈","name":"影视 | 18哈[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/18%E5%93%88.js"}
{"key":"drpy_js_567电影院","name":"影视 | 567电影院[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/567%E7%94%B5%E5%BD%B1%E9%99%A2.js"}
{"key":"drpy_js_Fun4K","name":"影视 | Fun4K[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/Fun4K.js"}
{"key":"drpy_js_KOK影院","name":"影视 | KOK影院[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/KOK%E5%BD%B1%E9%99%A2.js"}
{"key":"drpy_js_TVB云播","name":"影视 | TVB云播[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/TVB%E4%BA%91%E6%92%AD.js"}
{"key":"drpy_js_UrleBird[飞]","name":"影视 | UrleBird[飞][js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/UrleBird[%E9%A3%9E].js"}
{"key":"drpy_js_爱看影院","name":"影视 | 爱看影院[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%88%B1%E7%9C%8B%E5%BD%B1%E9%99%A2.js"}
{"key":"drpy_js_北川影视","name":"影视 | 北川影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%8C%97%E5%B7%9D%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_尘落影视","name":"影视 | 尘落影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%B0%98%E8%90%BD%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_达达龟","name":"影视 | 达达龟[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E8%BE%BE%E8%BE%BE%E9%BE%9F.js"}
{"key":"drpy_js_蛋蛋赞","name":"影视 | 蛋蛋赞[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E8%9B%8B%E8%9B%8B%E8%B5%9E.js"}
{"key":"drpy_js_多瑙影视","name":"影视 | 多瑙影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%A4%9A%E7%91%99%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_剧迷su","name":"影视 | 剧迷su[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%89%A7%E8%BF%B7su.js"}
{"key":"drpy_js_看韩剧","name":"影视 | 看韩剧[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%9C%8B%E9%9F%A9%E5%89%A7.js"}
{"key":"drpy_js_看了么","name":"影视 | 看了么[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%9C%8B%E4%BA%86%E4%B9%88.js"}
{"key":"drpy_js_蓝光影院","name":"影视 | 蓝光影院[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E8%93%9D%E5%85%89%E5%BD%B1%E9%99%A2.js"}
{"key":"drpy_js_首播影院","name":"影视 | 首播影院[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E9%A6%96%E6%92%AD%E5%BD%B1%E9%99%A2.js"}
{"key":"drpy_js_小白菜电影","name":"影视 | 小白菜电影[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%B0%8F%E7%99%BD%E8%8F%9C%E7%94%B5%E5%BD%B1.js"}
{"key":"drpy_js_影视工场","name":"影视 | 影视工场[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%BD%B1%E8%A7%86%E5%B7%A5%E5%9C%BA.js"}
{"key":"drpy_js_影视之家[V2]","name":"影视 | 影视之家[V2][js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%BD%B1%E8%A7%86%E4%B9%8B%E5%AE%B6[V2].js"}
{"key":"drpy_js_悠久影院","name":"影视 | 悠久影院[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E6%82%A0%E4%B9%85%E5%BD%B1%E9%99%A2.js"}
{"key":"drpy_js_中国人线上看","name":"影视 | 中国人线上看[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E4%B8%AD%E5%9B%BD%E4%BA%BA%E7%BA%BF%E4%B8%8A%E7%9C%8B.js"}
{"key":"drpy_js_555电影[V2]","name":"影视 | 555电影[V2]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/555%E7%94%B5%E5%BD%B1[V2].js"}
{"key":"drpy_js_69美剧[V2]","name":"影视 | 69美剧[V2]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/69%E7%BE%8E%E5%89%A7[V2].js"}
{"key":"drpy_js_cokemv[V2]","name":"影视 | cokemv[V2]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/cokemv[V2].js"}
{"key":"drpy_js_UM电影[V2]","name":"影视 | UM电影[V2]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/UM%E7%94%B5%E5%BD%B1[V2].js"}
{"key":"drpy_js_爱迪[V2]","name":"影视 | 爱迪[V2][js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%88%B1%E8%BF%AA[V2].js"}
{"key":"drpy_js_宝片[V2]","name":"影视 | 宝片[V2]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%AE%9D%E7%89%87[V2].js"}
{"key":"drpy_js_刺桐[V2]","name":"影视 | 刺桐[V2][js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%88%BA%E6%A1%90[V2].js"}
{"key":"drpy_js_咕噜[V2]","name":"影视 | 咕噜[V2]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%92%95%E5%99%9C[V2].js"}
{"key":"drpy_js_吼吼[V2]","name":"影视 | 吼吼[V2]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%90%BC%E5%90%BC[V2].js"}
{"key":"drpy_js_曲奇影视[V2]","name":"影视 | 曲奇影视[V2]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E6%9B%B2%E5%A5%87%E5%BD%B1%E8%A7%86[V2].js"}
{"key":"drpy_js_影探[V2]","name":"影视 | 影探[V2]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%BD%B1%E6%8E%A2[V2].js"}
{"key":"drpy_js_北极狐[V2]","name":"影视 | 北极狐[V2]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%8C%97%E6%9E%81%E7%8B%90[V2].js"}
{"key":"drpy_js_大米星球[V2]","name":"影视 | 大米星球[V2]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%A4%A7%E7%B1%B3%E6%98%9F%E7%90%83[V2].js"}
{"key":"drpy_js_奈飞狗[V2]","name":"影视 | 奈飞狗[V2]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%A5%88%E9%A3%9E%E7%8B%97[V2].js"}
{"key":"drpy_js_思古影视[V2]","name":"影视 | 思古影视[V2]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E6%80%9D%E5%8F%A4%E5%BD%B1%E8%A7%86[V2].js"}
{"key":"drpy_js_映迷[V2]","name":"影视 | 映迷[V2]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E6%98%A0%E8%BF%B7[V2].js"}
{"key":"drpy_js_美益达[V2]","name":"影视 | 美益达[V2]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%BE%8E%E7%9B%8A%E8%BE%BE[V2].js"}
{"key":"drpy_js_落攻阁影视[V2]","name":"影视 | 落攻阁影视[V2]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E8%90%BD%E6%94%BB%E9%98%81%E5%BD%B1%E8%A7%86[V2].js"}
{"key":"drpy_js_西门[V2]","name":"影视 | 西门[V2]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E8%A5%BF%E9%97%A8[V2].js"}
{"key":"drpy_js_路人甲[V2]","name":"影视 | 路人甲[V2]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E8%B7%AF%E4%BA%BA%E7%94%B2[V2].js"}
{"key":"drpy_js_鑫鑫[V2]","name":"影视 | 鑫鑫[V2]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E9%91%AB%E9%91%AB[V2].js"}
{"key":"drpy_js_4KHDR","name":"磁力 | 4KHDR[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/4khdr.js","playerType":"1", "searchable":1, "quickSearch":1, "changeable":1, "timeout":30}
{"key":"drpy_js_极影网","name":"磁力 | 极影网[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/jiyingw.js","playerType":"1", "searchable":1, "quickSearch":1, "changeable":1, "timeout":30}
{"key":"drpy_js_MP4US","name":"磁力 | MP4电影[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/mp4us.js","playerType":"1", "searchable":1, "quickSearch":1, "changeable":1, "timeout":30}
{"key":"drpy_js_电影港","name":"磁力 | 电影港[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/dygang.js","playerType":"1", "searchable":1, "quickSearch":1, "changeable":1, "timeout":30}
{"key":"drpy_js_kuba","name":"磁力 | 酷吧[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/kuba.js", "quickSearch":1, "changeable":1, "timeout":30}
{"key":"drpy_js_xb6v","name":"磁力 | 新版6v[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/xb6v.js","playerType":"1", "searchable":1, "quickSearch":1, "changeable":1, "timeout":30}
{"key":"drpy_js_美剧迷","name":"磁力 | 美剧迷[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/meijumi.js", "quickSearch":1, "changeable":1, "timeout":30}
{"key":"drpy_js_ddys","name":"影视 | 低端影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/ddys.js", "quickSearch":1, "changeable":1, "timeout":30}
{"key":"drpy_js_libvio","name":"影视 | libvio[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/libvio.js", "quickSearch":1, "changeable":1, "timeout":30}
{"key":"drpy_js_tzfile","name":"影视 | 团长影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/tzfile.js", "quickSearch":1, "changeable":1, "timeout":30}
{"key":"drpy_js_dydhhy","name":"影视 | dydhhy[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/dydhhy.js", "quickSearch":1, "changeable":1, "timeout":30}
{"key":"drpy_js_97tvs","name":"影视 | 97tvs[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/97tvs.js", "quickSearch":1, "changeable":1, "timeout":30}
{"key":"drpy_js_rrdyw","name":"影视 | rrdyw[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/rrdyw.js", "quickSearch":1, "changeable":1, "timeout":30}
{"key":"drpy_js_校长影视","name":"夸克 | 校长影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/xzys.js", "quickSearch":1, "changeable":1, "timeout":30}
{"key":"drpy_js_yyets","name":"夸克 | 人人影视搜[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/yyets.js", "quickSearch":1, "changeable":1, "timeout":30}
{"key":"drpy_js_奇妙搜[夸]","name":"夸克 | 奇妙搜[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/qimiao.js", "quickSearch":1, "changeable":1, "timeout":30}
{"key":"drpy_js_愛盤搜","name":"夸克 | 爱盘搜[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/aipanso.js", "quickSearch":1, "changeable":1, "timeout":30}
{"key":"drpy_js_趣盤搜","name":"夸克 | 趣盘搜[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/funletu.js", "quickSearch":1, "changeable":1, "timeout":30}
{"key":"drpy_js_meow","name":"影视 | meow搜[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/meow.js", "quickSearch":1, "changeable":1, "timeout":30}
{"key": "push_quark","name": "夸克 | 推送","type": 3,"api": "csp_Quark","changeable":0,"ext": "http://127.0.0.1:9978/file/TV/quark.txt", "timeout":30}
{"key":"push_agent","name":"手机 | 推送[jar]","type":3,"api":"csp_Push","searchable":0,"quickSearch":0,"changeable":0,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/token.json", "timeout":30}
{"key":"drpy_js_磁力熊[磁]","name":"磁力 | 磁力熊[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","searchable":1,"quickSearch":1,"changeable":0,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%A3%81%E5%8A%9B%E7%86%8A[%E7%A3%81].js", "timeout":30}
{"key":"drpy_js_6V新版[磁]","name":"磁力 | 6V新版[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","searchable":1,"quickSearch":1,"changeable":0,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/6V%E6%96%B0%E7%89%88[%E7%A3%81].js", "timeout":30}
{"key":"drpy_js_有声绘本网","name":"少儿 | 有声绘本[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","changeable":0,"style":{"type":"rect","ratio":1},"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E6%9C%89%E5%A3%B0%E7%BB%98%E6%9C%AC%E7%BD%91.js"}
{"key":"drpy_js_哔哩影视","name":"弹幕 | 哔哩影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","style":{"type":"rect","ratio":1.597},"changeable":0,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%93%94%E5%93%A9%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_310直播","name":"体育 | 310直播[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","changeable":0,"style":{"type":"rect","ratio":1},"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/310%E7%9B%B4%E6%92%AD.js"}
{"key":"drpy_js_88看球","name":"体育 | 88看球[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","changeable":0,"style":{"type":"rect","ratio":1},"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/88%E7%9C%8B%E7%90%83.js"}
{"key":"drpy_js_JRKAN直播","name":"体育 | JRKAN直播[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy.min.js","changeable":0,"style":{"type":"rect","ratio":1},"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/JRKAN%E7%9B%B4%E6%92%AD.js"}
{"key":"drpy_js_抓饭体育","name":"体育 | 抓饭体育[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy.min.js","changeable":0,"style":{"type":"rect","ratio":1},"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E6%8A%93%E9%A5%AD%E4%BD%93%E8%82%B2.js"}
{"key":"drpy_js_武享吧","name":"格斗 | 武享吧[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","changeable":0,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E6%AD%A6%E4%BA%AB%E5%90%A7.js"}
{"key":"drpy_js_Alist","name":"网盘 | Alist[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/alist.min.js","changeable":0,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/alist.json"}
{"key":"drpy_js_58动漫","name":"动漫 | 58动漫[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/58%E5%8A%A8%E6%BC%AB.js"}
{"key":"drpy_js_AGE动漫","name":"动漫 | AGE动漫[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/AGE%E5%8A%A8%E6%BC%AB.js"}
{"key":"drpy_js_Anime1动畫","name":"动漫 | Anime1动畫[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/Anime1%E5%8A%A8%E7%95%AB.js"}
{"key":"drpy_js_爱弹幕","name":"动漫 | 爱弹幕[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%88%B1%E5%BC%B9%E5%B9%95.js"}
{"key":"drpy_js_动漫岛","name":"动漫 | 动漫岛[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%8A%A8%E6%BC%AB%E5%B2%9B.js"}
{"key":"drpy_js_路漫漫","name":"动漫 | 路漫漫[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E8%B7%AF%E6%BC%AB%E6%BC%AB.js"}
{"key":"drpy_js_喵次元","name":"影视 | 喵次元[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%96%B5%E6%AC%A1%E5%85%83.js"}
{"key":"drpy_js_奇米动漫","name":"动漫 | 奇米动漫[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%A5%87%E7%B1%B3%E5%8A%A8%E6%BC%AB.js"}
{"key":"drpy_js_去看吧","name":"动漫 | 去看吧[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%8E%BB%E7%9C%8B%E5%90%A7.js"}
{"key":"drpy_js_曲奇动漫","name":"动漫 | 曲奇动漫[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E6%9B%B2%E5%A5%87%E5%8A%A8%E6%BC%AB.js"}
{"key":"drpy_js_异世界动漫漫","name":"动漫 | 异世界动漫[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%BC%82%E4%B8%96%E7%95%8C%E5%8A%A8%E6%BC%AB.js"}
{"key":"drpy_js_怡萱动漫","name":"动漫 | 怡萱动漫[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E6%80%A1%E8%90%B1%E5%8A%A8%E6%BC%AB.js"}
{"key":"drpy_js_A8音乐","name":"音频 | A8音乐[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/A8%E9%9F%B3%E4%B9%90.js"}
{"key":"drpy_js_啦啦DJ","name":"音频 | 啦啦DJ[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","changeable":0,"style":{"type":"rect","ratio":1},"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%95%A6%E5%95%A6DJ.js"}
{"key":"drpy_js_清风DJ","name":"音频 | 清风DJ[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","changeable":0,"style":{"type":"rect","ratio":1},"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E6%B8%85%E9%A3%8EDJ.js"}
{"key":"drpy_js_海洋听书","name":"听书 | 海洋听书[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","changeable":0,"style":{"type":"rect","ratio":1},"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E6%B5%B7%E6%B4%8B%E5%90%AC%E4%B9%A6.js"}
{"key":"drpy_js_六月听书","name":"听书 | 六月听书[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","changeable":0,"style":{"type":"rect","ratio":1},"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%85%AD%E6%9C%88%E5%90%AC%E4%B9%A6.js"}
{"key":"drpy_js_播客","name":"聚合 | 播客[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E6%92%AD%E5%AE%A2.js"}
{"key":"drpy_js_爱车MV","name":"MV | 爱车MV[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","changeable":0,"style":{"type":"rect","ratio":1},"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%88%B1%E8%BD%A6MV.js"}
{"key":"drpy_js_爱看机器人","name":"影视 | 爱看机器人[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","searchable":1,"quickSearch":1,"changeable":1,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%88%B1%E7%9C%8B%E6%9C%BA%E5%99%A8%E4%BA%BA.js"}
{"key":"drpy_js_ikanbot2","name":"影视 | 爱看机器人2[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","searchable":1,"quickSearch":1,"changeable":1,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/ikanbot2.js"}
{"key":"drpy_js_ikanbot3","name":"影视 | 爱看机器人3[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","searchable":1,"quickSearch":1,"changeable":1,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/ikanbot3.js"}
{"key":"drpy_js_jsapi2","name":"影视 | 百度测试[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/jsapi2.js"}
{"key":"drpy_js_139影视","name":"影视 | 139影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/139%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_348电影网","name":"影视 | 348电影网[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/348%E7%94%B5%E5%BD%B1%E7%BD%91.js"}
{"key":"drpy_js_4K电影网","name":"影视 | 4K电影网[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/4K%E7%94%B5%E5%BD%B1%E7%BD%91.js"}
{"key":"drpy_js_8号影院","name":"影视 | 8号影院[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/8%E5%8F%B7%E5%BD%B1%E9%99%A2.js"}
{"key":"drpy_js_JangoIndex","name":"影视 | JangoIndex[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/JangoIndex.js"}
{"key":"drpy_js_NY影院","name":"影视 | NY影院[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/NY%E5%BD%B1%E9%99%A2.js"}
{"key":"drpy_js_被窝电影","name":"影视 | 被窝电影[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E8%A2%AB%E7%AA%9D%E7%94%B5%E5%BD%B1.js"}
{"key":"drpy_js_厂长资源","name":"影视 | 厂长资源[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%8E%82%E9%95%BF%E8%B5%84%E6%BA%90.js"}
{"key":"drpy_js_楚门影院","name":"影视 | 楚门影院[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E6%A5%9A%E9%97%A8%E5%BD%B1%E9%99%A2.js"}
{"key":"drpy_js_大米星球","name":"影视 | 大米星球[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%A4%A7%E7%B1%B3%E6%98%9F%E7%90%83.js"}
{"key":"drpy_js_飞兔影视","name":"影视 | 飞兔影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E9%A3%9E%E5%85%94%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_海兔影院","name":"影视 | 海兔影院[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E6%B5%B7%E5%85%94%E5%BD%B1%E9%99%A2.js"}
{"key":"drpy_js_花猫TV","name":"影视 | 花猫TV[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E8%8A%B1%E7%8C%ABTV.js"}
{"key":"drpy_js_花屋影院","name":"影视 | 花屋影院[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E8%8A%B1%E5%B1%8B%E5%BD%B1%E9%99%A2.js"}
{"key":"drpy_js_开眼视频","name":"影视 | 开眼视频[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%BC%80%E7%9C%BC%E8%A7%86%E9%A2%91.js"}
{"key":"drpy_js_徕米TV","name":"影视 | 徕米TV[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%BE%95%E7%B1%B3TV.js"}
{"key":"drpy_js_乐鱼影视","name":"影视 | 乐鱼影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E4%B9%90%E9%B1%BC%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_美剧网","name":"影视 | 美剧网[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%BE%8E%E5%89%A7%E7%BD%91.js"}
{"key":"drpy_js_美视网","name":"影视 | 美视网[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%BE%8E%E8%A7%86%E7%BD%91.js"}
{"key":"drpy_js_米爱影视","name":"影视 | 米爱影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%B1%B3%E7%88%B1%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_免费看","name":"影视 | 免费看[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%85%8D%E8%B4%B9%E7%9C%8B.js"}
{"key":"drpy_js_奈飞中文","name":"影视 | 奈飞中文[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%A5%88%E9%A3%9E%E4%B8%AD%E6%96%87.js"}
{"key":"drpy_js_欧帝影院","name":"影视 | 欧帝影院[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E6%AC%A7%E5%B8%9D%E5%BD%B1%E9%99%A2.js"}
{"key":"drpy_js_皮皮鸭","name":"影视 | 皮皮鸭[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%9A%AE%E7%9A%AE%E9%B8%AD.js"}
{"key":"drpy_js_朴樱影视","name":"影视 | 朴樱影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E6%9C%B4%E6%A8%B1%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_秋霞影院","name":"影视 | 秋霞影院[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%A7%8B%E9%9C%9E.js"}
{"key":"drpy_js_热播之家","name":"影视 | 热播之家[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%83%AD%E6%92%AD%E4%B9%8B%E5%AE%B6.js"}
{"key":"drpy_js_人人影视","name":"影视 | 人人影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E4%BA%BA%E4%BA%BA%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_骚火电影","name":"影视 | 骚火电影[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E9%AA%9A%E7%81%AB%E7%94%B5%E5%BD%B1.js"}
{"key":"drpy_js_时光影视","name":"影视 | 时光影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E6%97%B6%E5%85%89%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_思古影视","name":"影视 | 思古影视","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E6%80%9D%E5%8F%A4%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_私人影院","name":"影视 | 私人影院[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%A7%81%E4%BA%BA%E5%BD%B1%E9%99%A2.js"}
{"key":"drpy_js_素白白","name":"影视 | 素白白[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%B4%A0%E7%99%BD%E7%99%BD.js"}
{"key":"drpy_js_网飞.TV","name":"影视 | 网飞.TV[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%BD%91%E9%A3%9E.TV.js"}
{"key":"drpy_js_西瓜影院","name":"影视 | 西瓜影院[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E8%A5%BF%E7%93%9C%E5%BD%B1%E9%99%A2.js"}
{"key":"drpy_js_蜥蜴影视","name":"影视 | 蜥蜴影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E8%9C%A5%E8%9C%B4%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_小狗影院","name":"影视 | 小狗影院[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%B0%8F%E7%8B%97%E5%BD%B1%E9%99%A2.js"}
{"key":"drpy_js_新视觉影视","name":"影视 | 新视觉影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E6%96%B0%E8%A7%86%E8%A7%89%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_星辰影院","name":"影视 | 星辰影院[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E6%98%9F%E8%BE%B0.js"}
{"key":"drpy_js_玄天","name":"影视 | 玄天[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%8E%84%E5%A4%A9.js"}
{"key":"drpy_js_映迷影院","name":"影视 | 映迷影院[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E6%98%A0%E8%BF%B7%E5%BD%B1%E9%99%A2.js"}
{"key":"drpy_js_中国人","name":"影视 | 中国人[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E4%B8%AD%E5%9B%BD%E4%BA%BA.js"}
{"key":"drpy_js_追剧迷","name":"影视 | 追剧迷[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E8%BF%BD%E5%89%A7%E8%BF%B7.js"}
{"key":"drpy_js_子子影视","name":"影视 | 子子影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%AD%90%E5%AD%90%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_大师兄影视","name":"起飞 | 大师兄影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%A4%A7%E5%B8%88%E5%85%84%E5%BD%B1%E8%A7%86.js"}
{"key":"drpy_js_华乐影院","name":"起飞 | 华乐影院[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%8D%8E%E4%B9%90%E5%BD%B1%E9%99%A2[%E9%A3%9E].js"}
{"key":"drpy_js_天天视频","name":"起飞 | 天天视频[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%A4%A9%E5%A4%A9%E8%A7%86%E9%A2%91[%E9%A3%9E].js"}
{"key":"drpy_js_起飞影院","name":"起飞 | 起飞影院[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E8%B5%B7%E9%A3%9E%E5%BD%B1%E9%99%A2.js"}
{"key":"drpy_js_兰花影院","name":"起飞 | 兰花影院[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%85%B0%E8%8A%B1%E5%BD%B1%E9%99%A2.js"}
{"key":"drpy_js_胖虎","name":"起飞 | 胖虎[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E8%83%96%E8%99%8E.js"}
{"key":"drpy_js_555影视[飞]","name":"起飞 | 555影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/555%E5%BD%B1%E8%A7%86[%E9%A3%9E].js"}
{"key":"drpy_js_if101[飞]","name":"起飞 | if101[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/if101[%E9%A3%9E].js"}
{"key":"drpy_js_KUBO影视[飞]","name":"起飞 | KUBO影视[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/KUBO%E5%BD%B1%E8%A7%86[%E9%A3%9E].js"}
{"key":"drpy_js_爱壹帆[飞]","name":"起飞 | 爱壹帆[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%88%B1%E5%A3%B9%E5%B8%86[%E9%A3%9E].js"}
{"key":"drpy_js_独播库[飞]","name":"起飞 | 独播库[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E7%8B%AC%E6%92%AD%E5%BA%93[%E9%A3%9E].js"}
{"key":"drpy_js_欧乐影院[飞]","name":"起飞 | 欧乐影院[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E6%AC%A7%E4%B9%90%E5%BD%B1%E9%99%A2[%E9%A3%9E].js"}
{"key":"drpy_js_小宝影院[飞]","name":"起飞 | 小宝影院[js]","type":3,"api":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/lib/drpy2.min.js","ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/js/%E5%B0%8F%E5%AE%9D%E5%BD%B1%E9%99%A2[%E9%A3%9E].js"}
{"key":"Gitcafe","name":"📀小纸条(搜索)","type":3,"api":"csp_Gitcafe","searchable":1,"quickSearch":1,"filterable":1,"ext":"http://127.0.0.1:9978/file/XYQTVBox/alitoken.txt"}
{"key":"csp_Zhaozy","name":"📀找资源(搜索)","type":3,"api":"csp_Zhaozy","searchable":1,"quickSearch":1,"filterable":0,"ext":"{\"username\":\"fanty\",\"password\":\"qqq111\",\"searchurl\":\"https://zhaoziyuan1.cc/so?filename={wd}\"}"}
{"key":"csp_AliPS","name":"📀喵狸盘搜(搜索)","type":3,"api":"csp_AliPS","searchable":1,"quickSearch":1,"filterable":0,"ext":"http://127.0.0.1:9978/file/XYQTVBox/alitoken.txt"}
{"key":"csp_Yisou","name":"📀易搜(搜索)","type":3,"api":"csp_Yisou","searchable":1,"quickSearch":1,"filterable":0,"ext":"http://127.0.0.1:9978/file/XYQTVBox/alitoken.txt"}
{"key":"csp_Upyunso","name":"📀UP云搜(搜索)","type":3,"api":"csp_Upyunso","searchable":1,"quickSearch":1,"filterable":0,"ext":"http://127.0.0.1:9978/file/XYQTVBox/alitoken.txt"}
{"key": "csp_XYQHiker_影搜","name":"📀影搜(XYQH)","type":3,"api":"csp_XYQHiker","searchable":1,"quickSearch":1,"filterable":1,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/XYQHiker/%E5%BD%B1%E6%90%9C.json"}
{"key": "csp_XYQHikerAL_玩偶哥哥","name":"📀玩偶哥哥(优)","type":3,"api":"csp_XYQHikerAL","searchable":1,"quickSearch":1,"filterable":1,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/XYQHiker/%E7%8E%A9%E5%81%B6%E5%93%A5%E5%93%A5.json"}
{"key": "csp_XYQHikerAL_玩偶妹妹","name":"📀玩偶妹妹(优)","type":3,"api":"csp_XYQHikerAL","searchable":1,"quickSearch":1,"filterable":1,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/XYQHiker/%E7%8E%A9%E5%81%B6%E5%A6%B9%E5%A6%B9.json"}
{"key": "csp_XYQHikerAL_云盘资源","name":"📀云盘资源(搜索)","type":3,"api":"csp_XYQHikerAL","searchable":1,"quickSearch":1,"filterable":1,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/XYQHiker/%E4%BA%91%E7%9B%98%E8%B5%84%E6%BA%90.json"}
{"key":"push_agent","name":"📽推送","type":3,"api":"csp_PushAgent","searchable":1,"quickSearch":1,"filterable":0,"ext":"http://127.0.0.1:9978/file/XYQTVBox/alitoken.txt"}
{"key": "csp_Mp4Mov","name": "🧲Mp4电影","type": 3,"api": "csp_Mp4Mov","searchable": 1,"quickSearch": 1,"filterable": 1,"ext":"https://www.padmp4.com"}
{"key":"csp_SeedHub","name":"🧲SeedHub","type":3,"api":"csp_SeedHub","searchable":1,"quickSearch":1,"filterable":1,"ext":"https://www.seedhub.cc"}
{"key":"csp_KubaCL","name":"🧲酷吧电影","type":3,"api":"csp_KubaCL","searchable":1,"quickSearch":1,"filterable":1,"ext":"https://www.kubady2.com"}
{"key":"csp_MeijuTT","name":"🧲美剧天堂","type":3,"api":"csp_MeijuTT","searchable":1,"quickSearch":1,"filterable":1,"ext":"https://www.meijutt.net"}
{"key":"csp_MeijuMi","name":"🧲美剧迷","type":3,"api":"csp_MeijuMi","searchable":1,"quickSearch":1,"filterable":1}
{"key":"csp_BLSGod","name":"🧲80S影视","type":3,"api":"csp_BLSGod","searchable":1,"quickSearch":1,"filterable":1}
{"key":"csp_Xunlei8","name":"🧲迅雷吧","type":3,"api":"csp_Xunlei8","searchable":1,"quickSearch":1,"filterable":1}
{"key":"csp_Kuaikan","name":"💡快看影视","type":3,"api":"csp_Kuaikan","searchable":1,"quickSearch":1,"filterable":1}
{"key":"csp_Czsapp","name":"🐞厂长资源","type":3,"api":"csp_Czsapp","playerType":2,"searchable":1,"quickSearch":1,"filterable":1,"ext":"https://www.czys.top"}
{"key":"csp_Bdys","name":"🐞哔嘀影视","type":3,"api":"csp_Bdys","searchable":1,"quickSearch":1,"filterable":1,"ext":"https://www.yjys02.com"}
{"key": "csp_XYQHiker_哔嘀影视","name":"🧲哔嘀影视(XYQH)","type":3,"api":"csp_XYQHiker","searchable":1,"quickSearch":1,"filterable":1,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/XYQHiker/%E5%93%94%E5%98%80%E5%BD%B1%E8%A7%86.json"}
{"key":"csp_Ddys","name":"🐞低端影视","type":3,"api":"csp_Ddys","searchable":1,"quickSearch":1,"filterable":1}
{"key":"csp_Kunyu77","name":"🐞77影视","type":3,"api":"csp_Kunyu77","searchable":1,"quickSearch":1,"filterable":1}
{"key":"csp_JianPian","name":"🔨荐片","type":3,"api":"csp_JianPian","playerType":1,"searchable":1,"quickSearch":1,"filterable":1,"ext":"http://39.108.238.168:20000"}
{"key": "csp_XYQHiker_兔小贝","name":"兔小贝(XYQH)","type":3,"api":"csp_XYQHiker","searchable":1,"quickSearch":1,"filterable":1,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/XYQHiker/%E5%85%94%E5%B0%8F%E8%B4%9D.json"}
{"key": "csp_XYQHiker_兔小贝2","name":"兔小贝2(XYQH)","type":3,"api":"csp_XYQHiker","searchable":0,"quickSearch":1,"filterable":1,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/XYQHiker/%E5%85%94%E5%B0%8F%E8%B4%9D2.json"}
{"key": "csp_XYQHiker_播视童趣","name":"播视童趣(XYQH)","type":3,"api":"csp_XYQHiker","searchable":0,"quickSearch":0,"filterable":1,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/XYQHiker/%E6%92%AD%E8%A7%86%E7%AB%A5%E8%B6%A3.json"}
{"key": "csp_XYQHiker_爱你短剧","name":"爱你短剧","type":3,"api":"csp_XYQHiker","searchable":1,"quickSearch":1,"filterable":1,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/XYQHiker/%E7%88%B1%E4%BD%A0%E7%9F%AD%E5%89%A7.json"}
{"key": "csp_XYQHiker_河马短剧","name":"河马短剧","type":3,"api":"csp_XYQHiker","searchable":1,"quickSearch":1,"filterable":1,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/XYQHiker/%E6%B2%B3%E9%A9%AC%E7%9F%AD%E5%89%A7.json"}
{"key": "csp_XYQHiker_短剧屋","name":"短剧屋","type":3,"api":"csp_XYQHiker","searchable":1,"quickSearch":1,"filterable":1,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/XYQHiker/%E7%9F%AD%E5%89%A7%E5%B1%8B.json"}
{"key": "csp_短剧网","name":"短剧网","type":3,"api":"csp_Duanjuw","searchable":1,"quickSearch":1,"filterable":1}
{"key": "csp_XYQHiker_农民影视","name":"🧑🏻‍农民影视","type":3,"api":"csp_XYQHiker","searchable":1,"quickSearch":1,"filterable":1,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/XYQHiker/%E5%86%9C%E6%B0%91%E5%BD%B1%E8%A7%86.json"}
{"key": "csp_XYQHiker_七新影视","name":"七新影视(XYQH)","type":3,"api":"csp_XYQHiker","searchable":1,"quickSearch":1,"filterable":1,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/XYQHiker/%E4%B8%83%E6%96%B0%E5%BD%B1%E8%A7%86.json"}
{"key": "csp_XYQHiker_可可影视","name":"可可影视(XYQH)","type":3,"api":"csp_XYQHiker","searchable":1,"quickSearch":1,"filterable":1,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/XYQHiker/%E5%8F%AF%E5%8F%AF%E5%BD%B1%E8%A7%86.json"}
{"key": "csp_XYQBiu_88看球","name":"88看球(XYQ)","type":3,"api":"csp_XYQBiu","searchable":0,"quickSearch":0,"filterable":0,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/XYQBiu/88%E7%9C%8B%E7%90%83.json"}
{"key": "csp_Yj1211","name": "📡JustLive","type": 3,"api": "csp_Yj1211","playerType":1,"searchable": 1,"quickSearch": 1,"filterable": 1}
{"key": "csp_XYQHiker_虎牙直播","name": "🐯虎牙直播(XYQH)","type": 3,"api": "csp_XYQHiker","searchable": 1,"quickSearch": 0,"filterable": 0,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/XYQHiker/%E8%99%8E%E7%89%99%E7%9B%B4%E6%92%AD.json"}
{"key": "csp_XYQHiker_斗鱼直播","name": "🐠斗鱼直播(XYQH)","type": 3,"api": "csp_XYQHiker","searchable": 1,"quickSearch": 1,"filterable": 0,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/XYQHiker/%E6%96%97%E9%B1%BC%E7%9B%B4%E6%92%AD.json"}
{"key": "csp_XYQBiu_网易CC直播","name": "🕸网易CC直播(XYQ)","type": 3,"api": "csp_XYQBiu","searchable": 0,"quickSearch": 0,"filterable": 0,"ext":"https://fastly.jsdelivr.net/gh/gaotianliuyun/gao@master/XYQBiu/%E7%BD%91%E6%98%93CC%E7%9B%B4%E6%92%AD.json"}

		
//---------------------------
{"key":"csp_Live2Vod_1","name":"💕电视直播","type":3,"api":"csp_Live2Vod","searchable":0,"ext":"问道华影$https://ghproxy.net/https://raw.githubusercontent.com/lzhmh/pd/main/30mob.php","jar":"https://raw.githubusercontent.com/lzhmh/jsjar/main/candymuj.jar"}],
//-----------------------key end----------
"parses": [
       {"name":"解析聚合","type":3,"url":"Demo"},
       {"name":"Json并发","type":2,"url":"Parallel"},
       {"name":"Json轮询","type":2,"url":"Sequence"},
       {"name":"播放不了点我试试吧","type": 3,"url":"Web" },
       {"name":"Web聚合","type": 3,"url":"Web" },

       {"name":"免費影視解析","url":"http://json.g9.pub:66/?url=","isActive":true,"id":9},
       {"name":"小藝","url":"https://xjx.tvcms.top/api/?key=86e9e99ae4e23391b0531a2489f57273&url=","isActive":true},
       {"name":"稻香","url":"https://vip.mosangkeji.com/api/?key=rRNvXAnOghBBLnC35c&url=","isActive":true},
       {"name":"雲加速","url":"https://im1907.top/?jx=","isActive":true},

       {"name":"🍭春盈77","type":0,"url":"https://jx.jsonplayer.com/player/?url=","flag":["qq","腾讯","qiyi","爱奇艺","奇艺","youku","优","mgtv","芒果","letv","leshi","LS","乐视","pptv","PPTV","sohu","bilibili","哔哩哔哩","哔哩"]},
       {"name":"春盈解析","type":1,"url":"http://119.91.123.253:2345/Api/yun.php?url=","ext":{"flag":["qq","腾讯","企鹅","IQiYi","qiyi","爱奇艺","奇艺","youku","YouKu","优酷","sohu","SoHu","搜狐","letv","LeShi","乐视","imgo","mgtv","MangGuo","芒果","SLYS4k","BYGA","luanzi","AliS","dxzy","bilibili","QEYSS","xigua","西瓜视频","腾讯视频","奇艺视频","优酷视频","芒果视频","乐视视频"],"header":{"User-Agent":"Dart/2.18(dart:io)"}}},
       {"name": "🐉欧歌vip","type": 1,"url": "http://106.54.39.252/公众号欧歌APP/jx/?ou=%E5%85%AC%E4%BC%97%E5%8F%B7%E6%AC%A7%E6%AD%8Capp&url="},
       {"name":"老猫迷","type":1,"url":"http://api.888484.xyz/神秘哥哥/super.php?v=","ext":{"flag":["qq","腾讯","qiyi","爱奇艺","奇艺","youku","优酷","tucheng","sohu","搜狐","letv","乐视","mgtv","芒果","tnmb","seven","yzm","aliyun","RJuMao","bilibili","1905","xinvip","XAL","qiqi","XALS","YuMi-vip"]}},
       {"name":"巧技","type":1,"url":"https://www.qiaoji8.com/tvbox/neibu.php?url=","ext":{"flag":["qq","腾讯","qiyi","爱奇艺","奇艺","youku","优酷","tucheng","sohu","搜狐","letv","乐视","mgtv","芒果","tnmb","seven","yzm","aliyun","RJuMao","bilibili","1905","xinvip","XAL","qiqi","XALS","YuMi-vip"]}},
       {"name":"293","type":1,"url":"http://47.98.234.2:7768/api.php?url=","ext": {"flag": ["qq","qiyi","mgtv","youku","letv","sohu","xigua","1905" ],"header": {"User-Agent":"Dart/2.14 (dart:io)" } } },
       {"name":"GGTV快速","type":1,"url":"https://play.fuqizhishi.com/mov/API.php?appkey=QQ172598364&url="},
       {"name":"云you秒解","type":1,"url":"https://play.fuqizhishi.com/maotv/API.php?appkey=xiongdimenbieguaiwodingbuzhulegailekey07201538&url="  },
       {"name":"诺讯解析②","type":1,"url":"https://vip.nxflv.com/home/api?uid=701203&key=bltuyCEFKLTX013679&url="},
       {"name":"秒播解析","type":1,"url":"https://www.hfyrw.com/json.php?url="},
       {"name":"必成解析","type":1,"url":" https://jisu.rongxingvr.top/api/?key=rCMmoKD0H0ShJ00u2f&url=","ext": {"flag": ["qq","qiyi","youku","pptv","le","sohu","bilibili","xigua","1905" ]}},
       {"name":"线路1","type":1,"url":"http://27.124.4.42:4567/jhjson/ceshi.php?url=","ext":{"flag":["qiyi","qq","letv","sohu","youku","mgtv","bilibili","wasu","xigua","1905"]}},
       {"name":"线路2","url":"http://81.71.48.249:4456/jsonc/293shipin.php?url=","type":1,"i":"77","ext":{"flag":["qiyi","爱奇艺","奇艺","qq","腾讯","youku","优酷","pptv","PPTV","letv","乐视","bilibili","哔哩哔哩","哔哩","mgtv","芒果"]}},
       {"name":"线路3","type":1,"url":"http://106.55.234.91:4433/?url=","ext":{"flag":["qiyi","qq","letv","sohu","youku","mgtv","bilibili","wasu","xigua","1905"]}},
       {"name":"线路4","type":1,"url":"http://81.71.48.249:4456/jsonc/longxia.php?url=","ext": {"flag": ["qq","qiyi","mgtv","youku","letv","sohu","xigua","1905"],"header": {"User-Agent":"Dart/2.14 (dart:io)"}}},
       {"name":"Pro","type":1,"url":"http://api.vip123kan.vip/?url=","ext": {"flag": ["youku","优酷","mgtv","芒果","qq","腾讯","qiyi","爱奇艺","qq","奇艺"]}},
       {"name":"parwix3","type":1,"url":"https://api.parwix.com:4433/analysis/json/?uid=1735&my=cejkmnuvyBEFINR056&url="},
       {"name":"综合/B站","type":1,"url":"https://vip.parwix.com:4433/player/?url="},
       {"name":"综合线路解析","type":1,"url":"https://laisoyiba.com/mov/s/?sv=3&url="},
       {"name":"高速接口","type":1,"url":"https://jsap.attakids.com/?url="},
       {"name":"OK解析2","type":1,"url":"https://api.okjx.cc:3389/jx.php?url="},
       {"name":"乐多资源","type":1,"url":"https://api.leduotv.com/wp-api/ifr.php?isDp=1&vid="},
       {"name":"人人迷","type":1,"url":"https://jx.blbo.cc:4433/?url="},
       {"name":"全民","type":1,"url":"https://jx.quanmingjiexi.com/?url="},
       {"name":"全民2","type":1,"url":"https://chaxun.truechat365.com/?url="},
       {"name":"PPJ蓝光解析","type":1,"url":"https://bf.ppjbk.cn/?url="},
       {"name":"PPJ弹幕解析2","type":1,"url":"https://bf.ppjbk.cn/bf/?url="},
       {"name":"m2090.","type":1,"url":"https://m2090.com/?url="},
       {"name":"云解析","type":1,"url":"https://jx.ppflv.com/?url="},
       {"name":"天翼解析","type":1,"url":"https://www.qianyicp.com/vip/vip_g.php?url="},
       {"name":"百域","type":1,"url":"https://jx.618g.com/?url="},
       {"name":"大幕","type":1,"url":"https://jx.52damu.com/dmjx/jiexi.php?url="},
       {"name":"RDHK","type":1,"url":"https://jx.rdhk.net/?v="},
       {"name":"淘电影","type":1,"url":"https://jx.vodjx.top/vip/?url="},
       {"name":"维多","type":1,"url":"https://jx.ivito.cn/?url="},
       {"name":"云端","type":1,"url":"https://sb.5gseo.net/?url="},
       {"name":"七哥","type":1,"url":"https://jx.mmkv.cn/tv.php?url="},
       {"name":"迪奥","type":1,"url":"https://123.1dior.cn/?url="},
       {"name":"游艺","type":1,"url":"https://api.u1o.net/?url="},
       {"name":"LE","type":1,"url":"https://lecurl.cn/?url="},
       {"name":"ckmov","type":1,"url":"https://www.ckmov.vip/api.php?url="},
       {"name":"playerjy/B站","type":1,"url":"https://jx.playerjy.com/?url="},
       {"name":"ccyjjd","type":1,"url":"https://ckmov.ccyjjd.com/ckmov/?url="},
       {"name":"诺诺","type":1,"url":"https://www.ckmov.com/?url="},
       {"name":"H8","type":1,"url":"https://www.h8jx.com/jiexi.php?url="},
       {"name":"BL","type":1,"url":"https://vip.bljiex.com/?v="},
       {"name":"解析la","type":1,"url":"https://api.jiexi.la/?url="},
       {"name":"MUTV","type":1,"url":"https://jiexi.janan.net/jiexi/?url="},
       {"name":"MAO","type":1,"url":"https://www.mtosz.com/m3u8.php?url="},
       {"name":"老板","type":1,"url":"https://vip.laobandq.com/jiexi.php?url="},
       {"name":"盘古","type":1,"url":"https://www.pangujiexi.cc/jiexi.php?url="},
       {"name":"盖世","type":1,"url":"https://www.gai4.com/?url="},
       {"name":"小蒋","type":1,"url":"https://www.kpezp.cn/jlexi.php?url="},
       {"name":"YiTV","type":1,"url":"https://jiexi.us/?url="},
       {"name":"星空","type":1,"url":"http://60jx.com/?url="},
       {"name":"17云","type":1,"url":"https://www.1717yun.com/jx/ty.php?url="},
       {"name":"云析","type":1,"url":"https://jx.yparse.com/index.php?url="},
       {"name":"8090","type":1,"url":"https://www.8090g.cn/?url="},
       {"name":"江湖","type":1,"url":"https://api.jhdyw.vip/?url="},
       {"name":"奇米","type":1,"url":"https://qimihe.com/?url="},
       {"name":"思云","type":1,"url":"https://jx.ap2p.cn/?url="},
       {"name":"听乐","type":1,"url":"https://jx.dj6u.com/?url="},
       {"name":"aijx","type":1,"url":"https://jiexi.t7g.cn/?url="},
       {"name":"52","type":1,"url":"https://vip.52jiexi.top/?url="},
       {"name":"黑米","type":1,"url":"https://www.myxin.top/jx/api/?url="},
       {"name":"豪华啦","type":1,"url":"https://api.lhh.la/vip/?url="},
       {"name":"凉城","type":1,"url":"https://jx.mw0.cc/?url="},
       {"name":"33t","type":1,"url":"https://www.33tn.cn/?url="},
       {"name":"180","type":1,"url":"https://jx.000180.top/jx/?url="},
       {"name":"黑云","type":1,"url":"https://jiexi.380k.com/?url="},
       {"name":"九八","type":1,"url":"https://jx.youyitv.com/?url="},

       {"name":"解析1","type":1,"url":"https://k.json.icu/home/api?type=ys&uid=6399107&key=bdefgntzFHIKNTYZ35&url="},
       {"name":"解析2","type":1,"url":"https://cache.json.icu/home/api?type=app&uid=6399107&key=bdefgntzFHIKNTYZ35&url="},
       {"name":"解析3","type":1,"url":"https://jx.bynote.top/API.php?url="},
       {"name":"parwix1","type":1,"url":"https://jx.parwix.com:4433/player/?url=","ext":{"flag":["qq","腾讯","qiyi","爱奇艺","奇艺","youku","优酷","mgtv","芒果","letv","乐视","pptv","PPTV","sohu","bilibili","哔哩哔哩","哔哩"]}},
       {"name":"parwix2","type":1,"url":"https://jx.parwix.com:4433/player/analysis.php?v=","ext":{"flag":["qq","腾讯","qiyi","爱奇艺","奇艺","youku","优酷","mgtv","芒果","letv","乐视","pptv","PPTV","sohu","bilibili","哔哩哔哩","哔哩"]}},
       {"name":"M3U8.TV","type":1,"url":"https://jx.m3u8.tv/jiexi/?url="},
       {"name":"OKjx嗅探","type":0,"url":"https://okjx.cc/?url="},
       {"name":"铭人云","type":0,"url":"https://parse.123mingren.com/?url="},
       {"name":"解析12","type":0,"url":"http://www.ckmov.vip/api.php?url="},
       {"name":"0523","type":1,"url":"https://go.yh0523.cn/y.cy?url="},
       {"name":"解析15ck","type":0,"url":"https://www.ckplayer.vip/jiexi/?url="},
       {"name":"解析16","type":0,"url":"https://svip.bljiex.cc/?v="},
       {"name":"解84","type":1,"url":"https://svip.bljiex.cc/?v="},

       {"name":"🐱0号","type":0,"url":"http://91fanli.top/m3u8/?url=","ext":{"header":{"User-Agent":"Mozilla/5.0"}}},
       {"name":"🐱1号诺讯","type":0,"url":"https://www.nxflv.com/?url=","ext":{"header":{"User-Agent":"Mozilla/5.0"}}},
       {"name":"🐱3号","type":0,"url":"https://jiexi.555jiexi.net:555/player/?url=","ext":{"header":{"User-Agent":"okhttp/4.1.0"}}},
       {"name":"🐱4号","type":0,"url":"https://api.okjx.cc:3389/5.php?url=","ext":{"header":{"User-Agent":"okhttp/4.1.0"}}},
       {"name":"🐱5号","type":0,"url":"https://dm.xmflv.com:4433/?url=","ext":{"header":{"User-Agent":"Mozilla/5.0"}}},
       {"name":"🐱6号夜幕","type":0,"url":"https://www.yemu.xyz/?url=","ext":{"header":{"User-Agent":"Mozilla/5.0"}}},
       {"name":"🐱7号","type":0,"url":"https://yparse.jn1.cc/index.php?url=","ext":{"header":{"User-Agent":"Mozilla/5.0"}}},
       {"name":"🐱8号","type":0,"url":"https://jx.zui.cm/?url=","ext":{"header":{"User-Agent":"Mozilla/5.0"}}},
       {"name":"🐱9号","type":0,"url":"https://vip.fuqizhishi.com/?v=","ext":{"header":{"User-Agent":"Mozilla/5.0"}}},
       {"name":"🐱10号","type":0,"url":"https://jx.m3u8.tv/jiexi/?url=","ext":{"header":{"User-Agent":"Mozilla/5.0"}}},
       {"name":"🐱11号","type":0,"url":"https://z1.m1907.cn/?jx=","ext":{"header":{"User-Agent":"Mozilla/5.0"}}},
       {"name":"🐱12号","type":0,"url":"https://www.mtosz.com/m3u8.php?url=","ext":{"header":{"User-Agent":"Mozilla/5.0"}}},
       {"name":"🐱13号","type":0,"url":"https://1717.ntryjd.net/yunapi/?url=","ext":{"header":{"User-Agent":"Mozilla/5.0"}}},
       {"name":"🐱14号","type":0,"url":"https://hxys.tv/bfq/?url=","ext":{"header":{"User-Agent":"Mozilla/5.0"}}},
       {"name":"🐱15号愛逗","type":0,"url":"https://jx.aidouer.net/?url=","ext":{"header":{"User-Agent":"Mozilla/5.0"}}},
       {"name":"🐱16号","type":0,"url":"https://js.5gseo.net:2828/?url=","ext":{"header":{"User-Agent":"Mozilla/5.0"}}},
       {"name":"🐱17号","type":0,"url":"https://www.xymav.com/?url=","ext":{"header":{"User-Agent":"Mozilla/5.0"}}},
       {"name":"🐱18号","type":0,"url":"http://api.wpsseo.cn/?v=","ext":{"header":{"User-Agent":"Mozilla/5.0"}}},
       {"name":"🐱19号","type":0,"url":"https://jx.cainisi.cf/?v=","ext":{"header":{"User-Agent":"okhttp/4.1.0"}}},
       {"name":"🐱20号","type":0,"url":"https://jx.kaiertv.com/jx/?url=","ext":{"header":{"User-Agent":"Mozilla/5.0"}}},
       {"name":"🐱21号","type":0,"url":"https://jx.ppjbk.cn/?url=","ext":{"header":{"User-Agent":"Mozilla/5.0"}}},
       {"name":"🐱22号","type":0,"url":"https://www.administratorw.com/video.php?url=","ext":{"header":{"User-Agent":"Mozilla/5.0"}}},
       {"name":"🐱23号","type":0,"url":"https://www.8090g.cn/jiexi/?url=","ext":{"header":{"User-Agent":"Mozilla/5.0"}}},
       {"name":"🐱24号","type":0,"url":"https://player.maqq.cn/?url=","ext":{"header":{"User-Agent":"Mozilla/5.0"}}},
       {"name":"🐱25号","type":0,"url":"https://jx.4kdv.com/?url=","ext":{"header":{"User-Agent":"Mozilla/5.0"}}},
       {"name":"🐱26号","type":0,"url":"http://vip.26db.cn/b/?url=","ext":{"header":{"User-Agent":"Mozilla/5.0"}}},
       {"name":"🐱27号","type":0,"url":"https://www.daga.cc/vip1/?url=","ext":{"header":{"User-Agent":"Mozilla/5.0"}}},
       {"name":"🐱28号","type":0,"url":"https://www.pouyun.com/?url=","ext":{"header":{"User-Agent":"Mozilla/5.0"}}},
       {"name":"🐱30号","type":0,"url":"https://jx.kingtail.xyz/?url=","ext":{"header":{"User-Agent":"Mozilla/5.0"}}},
       {"name":"🐱31号","type":0,"url":"https://www.mtosz.com/erzi.php?url=","ext":{"header":{"User-Agent":"Mozilla/5.0"}}},
       {"name":"🐱战狼","type":0,"url":"https://jx.zhanlangbu.com/?url","ext": {"flag": ["qq","腾讯","qiyi","爱奇艺","奇艺","youku","优酷","mgtv","芒果","letv","乐视","pptv","PPTV","sohu","bilibili","哔哩哔哩","哔哩"],"header": {"User-Agent":""}}},
       {"name":"🐱巧技解析","type":0,"url":"https://api.jiexi.la/?url=","ext":{"flag":["qq","腾讯","qiyi","爱奇艺","奇艺","youku","优酷","sohu","搜狐","letv","乐视","mgtv","芒果","rx","ltnb","bilibili","1905","xigua"]}},
       {"name":"🐱17云","type":0,"url":"https://www.1717yun.com/jx/ty.php?url=","ext":{"flag":["qq","腾讯","qiyi","爱奇艺","奇艺","youku","优酷","sohu","搜狐","letv","乐视","mgtv","芒果","rx","ltnb","bilibili","1905","xigua"]}},
       {"name":"🐱综合/B站/","type":0,"url":"https://jx.jsonplayer.com/player/?url=","showType":3},
       {"name":"🐱盘古","type":0,"url":"https://www.pangujiexi.com/pangu/?url=","ext":{"flag":["qq","qiyi","mgtv","youku","letv","sohu","xigua","1905","优播线路","腾播线路"],"header":{"User-Agent":"Dart/2.14 (dart:io)"}}},
       {"name":"🐱腾讯专用","type" : 1,"url" :"http://lanlan.ckflv.cn/?url=","ext": {"flag": ["qq","腾讯","qiyi","爱奇艺","奇艺","youku","优酷","mgtv","芒果","letv","乐视","pptv","PPTV","sohu","bilibili","哔哩哔哩","哔哩"],"header": {"User-Agent":"Mozilla/5.0" } } },
       {"name":"🐱冰豆","type":0,"url":"https://api.qianqi.net/vip/?url=","ext": {"flag": ["qq","腾讯","qiyi","爱奇艺","奇艺","youku","优酷","mgtv","芒果","letv","乐视","pptv","PPTV","sohu","bilibili","哔哩哔哩","哔哩"],"header": {"User-Agent":"" } } },
   
       {"name": "巧技","type": 1,"url": "http://pan.qiaoji8.com/tvbox/neibu.php?url=","ext": {"flag": ["qq","腾讯","qiyi","爱奇艺","奇艺","youku","优酷","sohu","搜狐","letv","乐视","mgtv","芒果","tnmb","seven","bilibili","1905"]}},
       {"name": "巧技二","type": 1,"url": "http://pan.qiaoji8.com/tvbox/gouzi.php?url=","ext": {"flag": ["qq","腾讯","qiyi","爱奇艺","奇艺","youku","优酷","sohu","搜狐","letv","乐视","mgtv","芒果","tnmb","seven","bilibili","1905","NetFilx"]}},
       {"name":"🐱芒果腾讯专用","type":0,"url":"https://jx.xmflv.com/?url=","ext": {"flag": ["qq","腾讯","qiyi","爱奇艺","奇艺","youku","优酷","mgtv","芒果","letv","乐视","pptv","PPTV","sohu","bilibili","哔哩哔哩","哔哩"],"header": {"User-Agent":""}}},
       {"name":"🐱腾讯备用","type": 0,"url":"https://go.yh0523.cn/y.cy?url=","ext": {"flag": ["qq","腾讯","qiyi","爱奇艺","奇艺","youku","优酷","mgtv","芒果","letv","乐视","pptv","PPTV","sohu","bilibili","哔哩哔哩","哔哩"],"header": {"User-Agent":""}}},

       {"name":"🐱ok","type":0,"url":"https://api.okjx.cc:3389/jx.php?url=","ext": {"flag": ["qq","腾讯","qiyi","爱奇艺","奇艺","youku","优酷","mgtv","芒果","letv","乐视","pptv","PPTV","sohu","bilibili","哔哩哔哩","哔哩"],"header": {"User-Agent":"Mozilla/5.0" }} },
       {"name":"🐱腾讯备用2","type":0,"url":"https://parse.mw0.cc/?url=","ext": {"flag": ["qq","腾讯","qiyi","爱奇艺","奇艺","youku","优酷","mgtv","芒果","letv","乐视","pptv","PPTV","sohu","bilibili","哔哩哔哩","哔哩"],"header": {"User-Agent":"Mozilla/5.0"  }  }  },
       {"name":"🐱手动点击诺讯","type":0,"url":"https://yun.nxflv.com/?url=","ext": {"flag": ["qq","腾讯","qiyi","爱奇艺","奇艺","youku","优酷","mgtv","芒果","letv","乐视","pptv","PPTV","sohu","bilibili","哔哩哔哩","哔哩"],"header": {"User-Agent":"" } } },
       {"name":"解03","type":1,"url":"http://115.231.218.97:1314/api/?key=RwOSJUQyDGtD5K2qJY&url="},
       {"name":"解04","type":1,"url":"https://jhjx.kuanjv.com/newky/?url="},
       {"name":"解05","type":1,"url":"http://ts.yjhan.com:8090/api/?key=Y4GefMCIQJz23mc06R&url="},
       {"name":"解06","type":1,"url":"https://json.hfyrw.com/mao.go?url="},
       {"name":"解08","type":1,"url":"http://47.100.138.210:91/home/api?type=ys&uid=7593435&key=ehortuyAHMNQTWX457&url="},
       {"name":"解09","type":1,"url":"https://jb.vjiangbei.com/home/api?type=ys&uid=281459&key=dhlotwxzABCIJMT189&url="},
       {"name":"解10","type":1,"url":"https://jf.96ym.cn/api/?key=4tuNi0EjxTYFzJIN5r&url="},
       {"name":"解11","type":1,"url":"https://jb.vjiangbei.com/home/api?type=ys&uid=2219260&key=hlmnpqswHIKQRSX146&url="},
       {"name":"解12","type":1,"url":"http://jf.96ym.cn/api/?key=c9bUhQL7YsuL7y8oFz&url="},
       {"name":"解13","type":1,"url":"http://42.157.128.85:880/analysis/json/?uid=2245&my=chorsvzDIKVWX34789&url="},
       {"name":"解14","type":1,"url":"http://23.224.174.74:5577/home/api?type=ys&uid=19722&key=aghknrsvxCDEGNRSUZ&url="},
       {"name":"解15","type":1,"url":"https://jx.7kjx.com/?url="},
       {"name":"解16","type":1,"url":"http://jiexi.kudian6.com/pzjx/zz.php?url="},
       {"name":"解17","type":1,"url":"http://47.100.138.210:91/home/api?type=ys&uid=243653&key=kqswxyABGHKLQSV127&url="},
       {"name":"解18","type":1,"url":"https://xt.gbxy.net.cn/api/?key=7gAmfK5typSVsg2Qnr&url="},
       {"name":"解19","type":1,"url":"https://svip.renrenmi.cc:2222/api/?key=nn4j8rukPXSVzR78E9&url="},
       {"name":"解20","type":1,"url":"https://kuba.renrenmi.cc:2266/api/?key=1PhqM8xRCbmfgwmcE2&url="},
       {"name":"解21","type":1,"url":"http://www.youhuifuligou.com/json/?id=1&url="},
       {"name":"解22","type":1,"url":"https://dd.mouliuk.com/home/api?type=ys&uid=12293&key=acfhkovxzDEIMPWX29&url="},
       {"name":"解23","type":1,"url":"https://vip.byteamone.cn/api/?key=vpO0packXeAp4XYCnA&url="},
       {"name":"解24","type":1,"url":"https://sbsb.i8k.cc/?url="},
       {"name":"解25","type":1,"url":"http://gq.bywdtk.cn/?url="},
       {"name":"解26","type":1,"url":"https://balabala.yatongle.com/api/?key=RuHZpg9zxigiLZRIyl&url="},
       {"name":"解27","type":1,"url":"http://jx.ledu8.cn/api/?key=P8QSgO61p1MpHV2ALn&url="},
       {"name":"解28","type":1,"url":"https://jb.vjiangbei.com/home/api?type=ys&uid=281459&key=cfnoprCDJKLNPQTY34&url="},
       {"name":"解29","type":1,"url":"http://47.100.138.210:91/home/api?type=ys&uid=1947441&key=bcfgjmuwCEORSVX237&url="},
       {"name":"解30","type":1,"url":"http://a.dxzj88.com/jhjson/?url="},
       {"name":"解31","type":1,"url":"https://svip.spchat.top/api/?key=SAl7tLs3Zzu5alSNtz&url="},
       {"name":"解32","type":1,"url":"https://vip.kpjx.cc/api/?key=3sKKYzWSxLmX1hnsMs&url="},
       {"name":"解33","type":1,"url":"http://47.100.138.210:91/home/api?type=ys&uid=1947441&key=bcfgjmuwCEORSVX237&url="},
       {"name":"解34","type":1,"url":"http://jf.jisutuku.top/api/?key=RHjXcjUTkyZnfWx9u4&url="},
       {"name":"解35","type":1,"url":"http://47.100.138.210:91/home/api?type=ys&uid=243653&key=kqswxyABGHKLQSV127&url="},
       {"name":"解36","type":1,"url":"http://42.157.128.85:880/analysis/json/?uid=2245&my=cdnouwxBHLMQSUVWZ1&url="},
       {"name":"解37","type":1,"url":"https://vip.rongxingvr.top/api/?key=JJEZkZIhzkA4cUtBfR&url="},
       {"name":"解38","type":1,"url":"https://jx.zhanlangbu.com/json.php/?url="},
       {"name":"解39","type":1,"url":"https://api.zakkpa.com:8888/analysis/json/?uid=39&my=ehklrtxzAFKLMNUXY2&url="},
       {"name":"解40","type":1,"url":"https://api.zakkpa.com:8888/analysis/json/?uid=39&my=bdfinvyBCDEJKUY089&url="},
       {"name":"解41","type":1,"url":"https://jx.kujiexi.net/m3u8.php?url="},
       {"name":"解42","type":1,"url":"http://jx.ykyunbo.com/m3u8.php?url="},
       {"name":"解43","type":1,"url":"https://player.aibozyplayer.com/m3u8/?url="},
       {"name":"解44","type":1,"url":"https://player.sewozyplayer.com/m3u8/?url="},
       {"name":"解45","type":1,"url":"https://help.siwazywcdn2.com:5278/m3u8.php?url="},
       {"name":"解46","type":1,"url":"https://player.leyuzy.net/?url="},
       {"name":"解47","type":1,"url":"https://api.xiusebf.com/m3u8/?url="},
       {"name":"解48","type":1,"url":"https://mgm3u8-player.com/player/DPm3u8.php?url="},
       {"name":"解49","type":1,"url":"https://player.77lehuo.com/aliplayer/?url="},
       {"name":"解50","type":1,"url":"https://jx.ykyunbo.com/m3u8.php?url="},
       {"name":"解51","type":1,"url":"http://www.ikukk.com/?url="},
       {"name":"解54","type":1,"url":"http://api.diliktv.xyz/vip/jx.php?url="},
       {"name":"解55","type":1,"url":"https://nbjx.vip/?url="},
       {"name":"解58","type":1,"url":"https://9kjx.com/?url="},
       {"name":"解59","type":1,"url":"https://dp.fqplayer.com/dplayer/?url="},
       {"name":"解61","type":1,"url":"https://api.iztyy.com/jiexi/?url="},
       {"name":"解62","type":1,"url":"https://www.91jxs.com/jiexi/?url="},
       {"name":"解63","type":1,"url":"http://vip.26db.cn/c/?url="},
       {"name":"解64","type":1,"url":"http://vip.26db.cn/f/?url="},
       {"name":"解65","type":1,"url":"http://vip.26db.cn/a/?url="},
       {"name":"解66","type":1,"url":"http://okjx.cc/?url="},
       {"name":"解67","type":1,"url":"http://jx.xdiaosi.com/?url="},
       {"name":"解68","type":1,"url":"http://jx.rdhk.net/?url="},
       {"name":"解72","type":1,"url":"http://gq.bywdtk.cn/?url="},
       {"name":"解73","type":1,"url":"https://api.zakkpa.com:8888/analysis/json/?uid=91&my=gjksuvCHIJLRS01268&url="},
       {"name":"解74","type":1,"url":"http://jx.ledu8.cn/api/?key=P8QSgO61p1MpHV2ALn&url="},
       {"name":"解75","type":1,"url":"https://json.legendwhb.cn/json.php/?url="},
       {"name":"解76","type":1,"url":"http://14.17.115.200:520/json.php?id=6e5LaYyU5JLs9aRawyGKwPkH7ZFr701z&url="},
       {"name":"解77","type":1,"url":"http://newjiexi.gotto.top/yun_apib.php/?url="},
       {"name":"解78","type":1,"url":"http://vipjh.chunbaotaiji.com/?url="},
       {"name":"解79","type":1,"url":"https://jhjx.ptygx.com/xttyjx.php/?url="},
       {"name":"解81","type":1,"url":"https://vip.laobandq.com/jiexi.php?url="},
       {"name":"解85","type":1,"url":"https://www.1717yun.com/api/?url="},
       {"name":"解89","type":1,"url":"https://api.qianqi.net/vip/?url="},
       {"name":"解87","type":1,"url":"https://www.ikukk.com/?url="},
       {"name":"解88","type":1,"url":"https://www.playm3u8.cn/jiexi.php?url="},
       {"name":"解89","type":1,"url":"https://vip.bljiex.com/?v="},
       {"name":"解92","type":1,"url":"http://47.100.138.210:92/?url="},
       {"name":"解93","type":1,"url":"https://humaosp.com/json.php?url="},
       {"name":"解94","type":1,"url":"https://jx.iztyy.com/svip/?url="},
       {"name":"解95","type":1,"url":"https://660e.com/?url="},
       {"name":"解96","type":1,"url":"https://www.8090.la/8090/?url="},
       {"name":"解97","type":1,"url":"https://jx.daidaitv.top:43810/?url="},
       {"name":"解98","type":1,"url":"https://www.vodjx.top/api/?key=XSQzk8KFK1I7FfPK5X&url="},
       {"name":"解99","type":1,"url":"https://www.vodjx.top/api/?key=XSQzk8KFK1I7FfPK5X&url="},
       {"name":"解100","type":1,"url":"https://z1.m1907.cn/?jx="},
       {"name":"解102","type":1,"url":"https://jx.renrenmi.cc/?url="},
       {"name":"解103","type":1,"url":"https://fast.rongxingvr.cn:8866/api/?key=J4mUIu3DrRtIOojDox&url="},
       {"name":"解104","type":1,"url":"https://fast.rongxingvr.cn:8866/api/?key=jtDZ22biNujOBLlgoe&url="},
       {"name":"解105","type":1,"url":"http://fast.rongxingvr.cn:99/api/?key=M3tZzS2q0oGrQ7aWlr&url="},
       {"name":"解106","type":1,"url":"https://fast.rongxingvr.cn:8866/api/?key=rmxOw7BpINuGIyWQng&url="},
       {"name":"解107","type":1,"url":"https://fast.rongxingvr.cn:8866/api/?key=nrR7koAyq9ajKId4nC&url="},
       {"name":"解108","type":1,"url":"https://supervip.rongxingvr.cn:8866/api/?key=nKn4eO8giUKSe8jxZU&url="},
       {"name":"解109","type":1,"url":"http://m2090.com/?url="},
       {"name":"解110","type":1,"url":"https://api.m3u8.tv:5678/home/api?type=ys&uid=1285201&key=bcikqtwxyADEGKUX36&url="},
       {"name":"解111","type":1,"url":"https://api.m3u8.tv:5678/home/api?type=ys&uid=998036&key=afhlnuvzDJLMOX3689&url="},
       {"name":"解112","type":1,"url":"https://api.m3u8.tv:5678/home/api?type=ys&uid=7743764&key=acgjlopuxACEHJLT48&url="},
       {"name":"解113","type":1,"url":"https://api.m3u8.tv:5678/home/api?type=ys&uid=1095368&key=cdgjpsuDFLNRTUVY03&url="},
       {"name":"解114","type":1,"url":"https://api.m3u8.tv:5678/home/api?type=ys&uid=123503&key=fgkqryzDEFLNQSTW69&url="},
       {"name":"解115","type":1,"url":"https://api.m3u8.tv:5678/home/api?type=ys&uid=7665652&key=dglmnwEFILMOPRW056&url="},
       {"name":"解116","type":1,"url":"https://api.m3u8.tv:5678/home/api?type=ys&uid=1525223&key=fhikpsvBCDFHJOSUZ8&url="},
       {"name":"解117","type":1,"url":"https://api.m3u8.tv:5678/home/api?type=ys&uid=1494542&key=ijmqvwxABEHILMOT48&url="},
       {"name":"解118","type":1,"url":"https://api.m3u8.tv:5678/home/api?type=ys&uid=594615&key=bcehpqtxCEGKMT0248&url="},
       {"name":"解119","type":1,"url":"https://api.m3u8.tv:5678/home/api?type=ys&uid=1931000&key=gktuvyzABEORSYZ135&url=","ext":{	"flag":["youku","优酷","qq","腾讯","mgtv","芒果"]}},
       {"name":"解120","type":1,"url":"https://api.m3u8.tv:5678/home/api?type=ys&uid=9105801&key=huwxFGILMOQSTUZ679&url=","ext":{"flag":["qq","腾讯","qiyi","爱奇艺","奇艺","youku","优酷","mgtv","芒果"]}},
       {"name":"解121","type":1,"url":"https://json.pangujiexi.com:12345/json.php?url=","ext":{"flag":["qq","腾讯","qiyi","爱奇艺","奇艺","youku","优酷","mgtv","芒果"]}},
       {"name":"解122","type":1,"url":"https://www.pangujiexi.com/pangu/?url="},
       {"name":"解析04","type":1,"url":"http://jf.tcspvip.com:246/home/api?type=ys&uid=65404&key=bjoprtvyABGIMPXZ27&url="},
       {"name":"播放呀","type":1,"url":"https://jx.vk95.com/xx/?url="},
       {"name":"想看资源","type":1,"url":"https://lyw28.com/m3u8/?url="},
       {"name":"bilibili","type":1,"url":"https://vip.23at.cn/home/api?type=ys&uid=4883852&key=adfimsvxzDKNOVX389&url=","ext":{	"flag":["bilibili"]}},
       {"name":"leduo","type":1,"url":"https://api.ldjx.cc/wp-api/getvodurl.php?token=1001&vid=","ext":{"flag":["leduo"]}},
       {"name":"duoduozy2","type":1,"url":"https://a.dxzj88.com/jxjx/dd.php?url=","ext":{"flag":["duoduozy"]}},
       {"name":"renrenmi2","type":1,"url":"https://a.dxzj88.com/jxrrm/jiami.php?url=","ext":{"flag":["rrm3u8"]}},
       {"name":"renrenmi3","type":1,"url":"https://sz.dxzj88.com/jxrjrm/jiaomi.php?url=","ext":{"flag":["rrm3u8"]}},
       {"name":"Pro2","type":1,"url":"https://vip.rongxingvr.top/api/?type=ys&key=JJEZkZIhzkA4cUtBfR&url=","ext":{"flag":["ltnb","rx","qiyi","爱奇艺","qq","奇艺","sohu","letv","youku","优酷","mgtv","芒果"]}},
       {"name":"2","type":1,"url":"https://jx.mczdyw.com/xg.php?url=","ext":{"flag":["mgtv","芒果"]}},
       {"name":"3","type":1,"url":"https://www.aiaine.com/api/?key=kVqmG5dAQ5dZTcECw8&url=","ext":{"flag":["youku","优酷","mgtv","芒果","qq","腾讯","qiyi","爱奇艺","qq","奇艺"]}},
       {"name":"4","type":1,"url":"https://svip.rongxingvr.top/api/?key=niBgMGXVdCQhsmeEBK&url=","ext":{	"flag":["youku","优酷","mgtv","芒果","qq","腾讯","qiyi","爱奇艺","qq","奇艺"]}},
       {"name":"8","type":1,"url":"https://app.iminna.com/jx/?url=","ext":{"flag":["youku","优酷","mgtv","芒果","qq","腾讯","qiyi","爱奇艺","qq","奇艺"]}},
       {"name":"初心影视1","type":1,"url":"http://jhpc.manduhu.com/j1217.php?url=","ext":{"flag":["youku","优酷","qq","腾讯","mgtv","芒果"]}},
       {"name":"飓风影院2","type":1,"url":"https://vvip.funsline.cn/api/?key=3xWfEoDf4V9p9Y20CR&url=","ext":{"flag":["ziqie","youku","优酷","qiyi","爱奇艺","奇艺","mgtv","芒果","qq","腾讯"]}},
       {"name":"我爱电影网","type":1,"url":"https://jhpc.manduhu.com/j1217.php?url=","ext":{"flag":["qiyi","爱奇艺","奇艺","mgtv","芒果","youku","优酷","pptv","PPTV"]}},
       {"name":"江湖解析","type":1,"url":"http://103.40.240.46/jh/?url=","ext":{	"flag":["renrenmi","qq","腾讯","youku","优酷","mgtv","芒果","xigua","西瓜"]}},
       {"name":"王牌","type":1,"url":"https://za.kuanjv.com/?url=","ext":{"flag":["qq","腾讯","qiyi","爱奇艺","奇艺","youku","优酷","mgtv","芒果","搜狐","sohu","letv","乐视","bilibili","哔哩哔哩","哔哩","xigua","西瓜"]}},
       {"name":"我爱电影网","type":1,"url":"https://jhpc.manduhu.com/j1217.php?url=","ext":{"flag":["qq","腾讯","qiyi","爱奇艺","奇艺","youku","优酷","mgtv","芒果","乐视","letv","PPTV","pptv","bilibili","哔哩哔哩","哔哩"]}},
       {"name":"欢雨","type":1,"url":"http://www.youhuifuligou.com/json/?id=7&url=","ext":{"flag":["qq","腾讯","qiyi","爱奇艺","奇艺","youku","优酷","letv","乐视","xigua","西瓜"]}},
       {"name":"hfyrw","type":1,"url":"https://json.hfyrw.com/mao.go?url=","ext":{"flag":["ltnb","renrenmi"]}},
       {"name":"aiaine02","type":1,"url":"https://vip.aiaine.com/api/?key=8FN8gNAySnvJiMllxZ&url=","ext":{"flag":["ltnb","renrenmi","xfyun","miaoparty","miaoparty2","miaoparty3","longteng","xueren"]}},
       {"name":"五一解析","type":1,"url":"https://json.5lp.net/json.php?url=","ext":{"flag":["ltnb","renrenmi","rx","rongxing"]}},
       {"name":"RongXingVR","type":1,"url":"https://vip.rongxingvr.top/api/?key=JJEZkZIhzkA4cUtBfR&url=","ext":{"flag":["renrenmi","rx","rongxing","mgtv","芒果","bilibili","哔哩哔哩","哔哩"]}},
       {"name":"jx165","type":1,"url":"https://ltjx.kuaixiao.vip/home/api?type=ys&uid=506916&key=dlmpwBHIKLMPQRVW23&url=","ext":{"flag":["ltnb"]}},
       {"name":"J13","type":1,"url":"https://languangyingshiziyuan.1080zy.top/longtengzy.php/?url=","ext":{"flag":["ltnb"]}},
       {"name":"xfyun云","type":1,"url":"https://vip.xfyun.one/home/api?type=ys&uid=2581923&key=ceijpquvBMOSUVXZ23&url=","ext":{"flag":["xfyun"]}},
       {"name":"Wuduzy","type":1,"url":"https://aa.xkys.tv/json.php?url=","ext":{"flag":["wuduzy"]}},
       {"name":"LTRX","type":1,"url":"https://svip.spchat.top/api/?type=ys&key=bKemW41JnxmQb4l67h&url=","ext":{"flag":["rx"]}},
       {"name":"喵派对资源3","type":1,"url":"https://vip.aiaine.com/api/?key=fOWaGgFU45zlIjvbHI&url=","ext":{"flag":["ltnb","renrenmi"]}},
       {"name":"喵派对资源2","type":1,"url":"https://svip.iremind.me/api/?key=A5Db8HF8c8FSIOR6R1&url=","ext":{"flag":["renrenmi","qq","腾讯","qiyi","爱奇艺","奇艺","youku","优酷","mgtv","芒果","bilibili","哔哩哔哩","哔哩","sohu"]}},
       {"name":"leduotv","type":1,"url":"https://api.leduotv.com/wp-api/getvodurl.php?vid=","ext":{"flag":["leduo"]}},
       {"name":"OJBK","type":0,"url":"https://jmwl.qd234.cn/v/?v=","ext":{"flag":["ltnb","renrenmi","rx","xfyun","muxm3u8","xigua","xueren","qq","腾讯","qiyi","爱奇艺","奇艺","youku","优酷","mgtv","芒果","bilibili","哔哩哔哩","哔哩","pptv","PPTV","sohu","letv"]}},
       {"name":"M117","type":0,"url":"http://1.117.152.239:39000/?url="},
       {"name":"xuerenweb","type":0,"url":"https://s.2tu.uk/?url=","ext":{"flag":["xueren"]}},
       {"name":"xuerenweb2","type":0,"url":"https://xrm3u8.qd234.cn/?url=","ext":{"flag":["xueren"]}},
       {"name":"美剧虫","type":0,"url":"https://jx.daiguaji.com/?url=","ext":{"flag":["zijian"]}},
       {"name":"miao","type":0,"url":"https://jx.58g8.com/1/?url=","ext":{"flag":["miaoparty"]}},
       {"name":"万能解析","type":0,"url":"https://vip.legendwhb.cn/m3u8.php?url=","ext":{"flag":["ltnb","renrenmi","qq","腾讯","qiyi","爱奇艺","奇艺","youku","优酷","mgtv","芒果","bilibili","哔哩哔哩","哔哩"]}},
       {"name":"ltnb04","type":0,"url":"https://vip.bljiex.com/?v=","ext":{"flag":["ltnb"]}},
       {"name":"CL4K01","type":0,"url":"https://ys.ling00.cn/CL4K/?url=","ext":{"flag":["CL4K","qq","腾讯"]}},
       {"name":"CL4K02","type":0,"url":"https://app.okmedcos.com/4k/?url=","ext":{"flag":["CL4K","qq","腾讯","pptv","PPTV"]}},	
       {"name":"-全看-","type":0,"url":"https://jx.quankan.app/?url="},
       {"name":"-左岸-","type":1,"url":"http://110.42.2.247:880/analysis/json/?uid=2449&my=acfgikquvzFGJRW459&url="},
       {"name":"GGTV快速","type":1,"url":"https://play.fuqizhishi.com/ganggang/API.php?appkey=QQ172598364&url="},
       {"name":"解析02","type":1,"url":"https://hc.izny.cn/json.php?url="},
       {"name":"恩哥","type":1,"url":"http://newjiexi.gotka.top/keyu3.php?url=","ext":{"flag":["qq","腾讯","qiyi","爱奇艺","奇艺","youku","优酷","mgtv","芒果","letv","乐视","pptv","PPTV","sohu","bilibili","哔哩哔哩","哔哩"],"header":{"User-Agent":"okhttp/4.1.0"}}},
       {"name":"365","type":0,"url":"https://chaxun.truechat365.com/?url=","ext":{"flag":["qq","腾讯","qiyi","iqiyi","爱奇艺","奇艺","youku","优酷","mgtv","芒果","letv","乐视","pptv","PPTV","sohu","bilibili","哔哩哔哩","哔哩"]}},
       {"name":"8old","type":0,"url":"https://www.m3u8.tv.cdn.8old.cn/jx.php?url=","ext":{"flag":["qq","腾讯","qiyi","iqiyi","爱奇艺","奇艺","youku","优酷","mgtv","芒果","letv","乐视","pptv","PPTV","sohu","bilibili","哔哩哔哩","哔哩"]}},
       {"name":"解析06","type":0,"url":"https://vip.parwix.com:4433/player/?url="},
       {"name":"rx2","type":1,"url":"http://rxjx.kuanjv.com/allm3u8.php?url="},
       {"name":"云端1","type":0,"url":"https://js.52jx.top:2525/?url="},
       {"name":"云端2","type":0,"url":"https://sb.5gseo.net/?url="},
       {"name":"💋So丶","type":0,"url":" https://tljiaqing.nde.tw/m3u8/?url="},
       {"name":"神2","type":0,"url":"https://h5.freejson.xyz/player/?url="},
       {"name":"神3","type":1,"url":"http://api.ckflv.cn/?url=","ext":{"flag":["qiyi","iqiyi","奇艺","爱奇艺","qq","腾讯","youku","优酷","pptv","PPTV","letv","乐视","bilibili","哔哩哔哩","哔哩","mgtv","芒果","xigua","西瓜","sohu","搜狐","cntv","cctv","央视","1905","m1905"]}},
       {"name":"神4","type":0,"url":"https://freejx.rx88.top:1234/?url="},
       {"name":"觅知","type":1,"url":"https://jx.255tv.cn/api/?key=4nk3dhZkAWbHTNpP3n&url=","ext":{"flag":["qiyi","iqiyi","奇艺","爱奇艺","qq","腾讯","youku","优酷","pptv","PPTV","letv","乐视","bilibili","哔哩哔哩","哔哩","mgtv","芒果","xigua","西瓜","sohu","搜狐","cntv","cctv","央视","1905","m1905"]}},
       {"name":"融兴","type":1,"url":"https://svip.rongxingvr.top/api/?key=4gb6ui9qfap4kLrvb2&url=","ext":{"flag":["qiyi","iqiyi","奇艺","爱奇艺","qq","腾讯","youku","优酷","pptv","PPTV","letv","乐视","bilibili","哔哩哔哩","哔哩","mgtv","芒果","xigua","西瓜","sohu","搜狐","cntv","cctv","央视","1905","m1905"]}},
       {"name":"左岸","type":1,"url":"http://110.42.2.115:880/analysis/json/?uid=2284&my=efghjmxzADEFIS0268&url=","ext":{"flag":["qiyi","iqiyi","奇艺","爱奇艺","qq","腾讯","youku","优酷","pptv","PPTV","letv","乐视","bilibili","哔哩哔哩","哔哩","mgtv","芒果","xigua","西瓜","sohu","搜狐","cntv","cctv","央视","1905","m1905"]}},
       {"name":"乐喵","type":1,"url":"http://jf.lemiaoyun.cn/home/api?type=ys&uid=149204&key=aceqstuvzABDJPTYZ0&url=","ext":{"flag":["qiyi","iqiyi","奇艺","爱奇艺","qq","腾讯","youku","优酷","pptv","PPTV","letv","乐视","bilibili","哔哩哔哩","哔哩","mgtv","芒果","xigua","西瓜","sohu","搜狐","cntv","cctv","央视","1905","m1905"]}},
       {"name":"猫咪","type":1,"url":"http://api.xiaomaomi.tv/home/api?type=ys&uid=8728968&key=cdkmqvyzFIJPRT2349&url=","ext":{"flag":["qiyi","iqiyi","奇艺","爱奇艺","qq","腾讯","youku","优酷","pptv","PPTV","letv","乐视","bilibili","哔哩哔哩","哔哩","mgtv","芒果","xigua","西瓜","sohu","搜狐","cntv","cctv","央视","1905","m1905"]}},
       {"name":"灵谷","type":1,"url":"http://s.lingutv.cn/?url=","ext":{"flag":["qiyi","iqiyi","奇艺","爱奇艺","qq","腾讯","youku","优酷","pptv","PPTV","letv","乐视","bilibili","哔哩哔哩","哔哩","mgtv","芒果","xigua","西瓜","sohu","搜狐","cntv","cctv","央视","1905","m1905"]}},
       {"name":"2080kk","type":1,"url":"https://v.2080kk.com/home/api?type=ys&uid=1308653&key=behnpstwxBCHJMQ029&url=","ext":{"flag":["qiyi","iqiyi","奇艺","爱奇艺","qq","腾讯","youku","优酷","pptv","PPTV","letv","乐视","bilibili","哔哩哔哩","哔哩","mgtv","芒果","xigua","西瓜","sohu","搜狐","cntv","cctv","央视","1905","m1905"]}},
       {"name":"江湖","type":1,"url":"http://211.99.99.236:4567/jhjson/ceshi.php?url=","ext":{"flag":["qiyi","iqiyi","奇艺","爱奇艺","qq","腾讯","youku","优酷","pptv","PPTV","letv","乐视","bilibili","哔哩哔哩","哔哩","mgtv","芒果","xigua","西瓜","sohu","搜狐","cntv","cctv","央视","1905","m1905"]}},
       {"name":"纯净/B站","url":"https://z1.m1907.top/?eps=0&jx=","type":0},
       {"name":"NNXV","url":"https://jx.nnxv.cn/tv.php?url=","type":0},
       {"name":"playerjy/B站","url":"https://jx.playerjy.com/?ads=0&url=","type":0},
       {"name":"优酷必解","type":0,"url":"https://jx.iztyy.com/Bei/?url=","ext": {"flag": ["qiyi","爱奇艺","奇艺","youku","优酷","mgtv","芒果","letv","乐视","pptv","PPTV","sohu","bilibili","哔哩哔哩","哔哩"],"header": {"User-Agent":"" } }  },
       {"name":"综合线路","url":"https://zhihuweb.com/player.html?url=","type":0},
       {"name":"春盈解析","type":1,"url":"http://www.quanminjiexi.com//jiexi/?jx="},
       {"name":"春盈嗅探","type":0,"url":"https://jx.jsonplayer.com/player/?=&url=","ext": {"flag": ["qq","腾讯","qiyi","iqiyi","爱奇艺","奇艺","youku","yk","优酷","mgtv","imgo","芒果"]}},
       
       {"name": "小新","type": 1,"url": "http://xiaoxin.1080p.fun/home/api?type=ys&uid=13270&key=cehklprBCEPUVWY234&url="},
       {"name": "哥哥们","type": 1,"url": "http://jx.wogg.link:63/jiexi/饭特析.php?url="},
       {"name": "zhanglang","type": 0,"url": "https://jx.zhanlangbu.com/?url=","ext": {"flag": ["qq", "腾讯", "qiyi", "爱奇艺", "奇艺", "youku", "优酷", "mgtv", "芒果", "letv", "乐视", "pptv", "PPTV", "sohu", "bilibili", "哔哩哔哩", "哔哩"],"header":{"User-Agent":"okhttp/4.1.0"}}}, 
       {"name": "jsonplayer","type": 0,"url": "https://jx.jsonplayer.com/player/?url=","ext": {"flag": ["qq", "腾讯", "qiyi", "爱奇艺", "奇艺", "youku", "优酷", "mgtv", "芒果", "letv", "乐视", "pptv", "PPTV", "sohu", "bilibili", "哔哩哔哩", "哔哩"],"header":{"User-Agent":"okhttp/4.1.0"}}},
       {"name": "bozrc","type": 0,"url": "https://jx.bozrc.com:4433/player/?url=","ext": {"flag": ["qq", "腾讯", "qiyi", "爱奇艺", "奇艺", "youku", "优酷", "mgtv", "芒果", "letv", "乐视", "pptv", "PPTV", "sohu", "bilibili", "哔哩哔哩", "哔哩"],"header":{"User-Agent":"okhttp/4.1.0"}}},
       {"name": "ckmov","type": 0,"url": "https://yun.ckmov.com/?url=","ext": {"flag": ["qq", "腾讯", "qiyi", "爱奇艺", "奇艺", "youku", "优酷", "mgtv", "芒果", "letv", "乐视", "pptv", "PPTV", "sohu", "bilibili", "哔哩哔哩", "哔哩"]}},
       {"name": "m3u8","type": 0,"url": "https://jx.m3u8.pw/?url="},
       {"name":"777","type": 0,"url":"https://jx.777jiexi.com/player/?url=","ext": {"flag": ["qq","腾讯","企鹅","IQiYi","qiyi","爱奇艺","奇艺","youku","YouKu","优酷","sohu","SoHu","搜狐","letv","LeShi","乐视","imgo","mgtv","MangGuo","芒果","SLYS4k","BYGA","luanzi","AliS","dxzy","bilibili","QEYSS","xigua","西瓜视频","腾讯视频","奇艺视频","优酷视频","芒果视频","乐视视频"]}},
       {"name":"播放不了点我试试吧1","type": 0,"url":"https://jxdp.codermart.net/?url=","ext": {"flag": ["qq","腾讯","企鹅","IQiYi","qiyi","爱奇艺","奇艺","youku","YouKu","优酷","sohu","SoHu","搜狐","letv","LeShi","乐视","imgo","mgtv","MangGuo","芒果","SLYS4k","BYGA","luanzi","AliS","dxzy","bilibili","QEYSS","xigua","西瓜视频","腾讯视频","奇艺视频","优酷视频","芒果视频","乐视视频"]}},
       {"name":"播放不了点我试试吧4","type":0,"url":"http://vip.lovctv.com/VIP/?url="},
       {"name":"vip嗅探","type":0,"url":"https://vip.lianfaka.com/vip/?url=","ext": {"flag": ["qq","腾讯","qiyi","爱奇艺","奇艺","youku","优酷","mgtv","芒果","imgo","letv","乐视","pptv","PPTV","sohu","bilibili","哔哩哔哩","哔哩"],"header": {"User-Agent":"okhttp/4.1.0"}}},
       {"name":"闲鱼嗅探","type":0,"url":"https://jx.xyflv.com/?url=","ext": {"flag": ["qq","腾讯","qiyi","iqiyi","爱奇艺","奇艺","youku","yk","优酷","mgtv","imgo","芒果"]}}],

//===========解析完成==================================,

//"flags": ["youku","qq","QQ","iqiyi","qiyi","imgo","xueren","m1905","qiyi","letv","sohu","tudou","pptv","PPTV","dbm3u8","mgtv","wasu","bilibili","le","duoduozy","renrenmi","xigua","优酷","西瓜","乐视","芒果","腾讯","爱奇艺","奇艺","ltnb","rx","SLYS4k","BYGA","BYGB","luanzi","dxzy",,"QEYSS","aliyun","AliS","122","chuangying","CL4K","xfyun","wuduzy","wasu","bilibili","renrenmi","xmm","xigua","m1905","funshion","哔哩哔哩","哔哩","西瓜视频","腾讯视频","奇艺视频","优酷视频","芒果视频","乐视视频","FY","fy","FeiYun","feiyun","飞云"],

"flags": ["youku","qq","iqiyi","imgo","xueren","m1905","qiyi","letv","sohu","tudou","pptv","dbm3u8","mgtv","wasu","bilibili","le","duoduozy","renrenmi","xigua","优酷","西瓜","乐视","芒果","腾讯","爱奇艺","奇艺","ltnb","rx","CL4K","xfyun","wuduzy","哔哩哔哩","哔哩"],

"doh":[{"name":"Google","url":"https://dns.google/dns-query","ips":["8.8.4.4","8.8.8.8"]},
       {"name":"Cloudflare","url":"https://cloudflare-dns.com/dns-query","ips":["1.1.1.1","1.0.0.1","2606:4700:4700::1111","2606:4700:4700::1001"]},
       {"name":"AdGuard","url":"https://dns.adguard.com/dns-query","ips":["94.140.14.140","94.140.14.141"]},
       {"name":"DNSWatch","url":"https://resolver2.dns.watch/dns-query","ips":["84.200.69.80","84.200.70.40"]},
       {"name":"Quad9","url":"https://dns.quad9.net/dns-quer","ips":["9.9.9.9","149.112.112.112"]}],
 
//过滤
"rules":[
{"host":"www.djuu.com","rule":["mp4.djuu.com","m4a"]},
{"host":"www.sharenice.net","rule":["huoshan.com","/item/video/"],"filter":[]},
{"host":"www.sharenice.net","rule":["sovv.qianpailive.com","vid="],"filter":[]},
{"host":"www.sharenice.net","rule":["douyin.com","/play/"]},
{"host":"m.ysxs8.vip","rule":["ysting.ysxs8.vip:81","xmcdn.com"],"filter":[]},
{"host":"hdmoli.com","rule":[".m3u8"]},{"host":"https://api.live.bilibili.com","rule":["bilivideo.com","/index.m3u8"],"filter":["data.bilibili.com/log/web","i0.hdslb.com/bfs/live/"]},
{"host":"www.agemys.cc","rule":["cdn-tos","obj/tos-cn"]},
{"host":"www.fun4k.com","rule":["https://hd.ijycnd.com/play","index.m3u8"]},
{"host":"zjmiao.com","rule":["play.videomiao.vip/API.php","time=","key=","path="]},
{"name":"proxy","hosts":["raw.github.com","googlevideo.com","cdn.v82u1l.com","cdn.iz8qkg.com","cdn.kin6c1.com","c.biggggg.com","c.olddddd.com","haiwaikan.com","www.histar.tv","youtube.com","uhibo.com",".*boku.*",".*nivod.*",".*ulivetv.*"]},
{"name":"海外看","hosts":["haiwaikan"],"regex":["8.1748","10.0099","10.3333"]},
{"name":"暴风廣告","hosts":["bfzy","s5.bfzycdn"],"regex":["#EXT-X-DISCONTINUITY\\r*\\n*#EXTINF:3,[\\s\\S]*?#EXT-X-DISCONTINUITY"]},
{"name":"星星","hosts":["aws.ulivetv.net"],"regex":["#EXT-X-DISCONTINUITY\\r*\\n*#EXTINF:8,[\\s\\S]*?#EXT-X-DISCONTINUITY","#EXT-X-DISCONTINUITY\\r*\\n*#EXTINF:9,[\\s\\S]*?#EXT-X-DISCONTINUITY"]},
{"name":"量子廣告","hosts":["vip.lz","hd.lz","v.cdnlz"],"regex":["#EXT-X-DISCONTINUITY\\r*\\n*#EXTINF:6.433333,[\\s\\S]*?#EXT-X-DISCONTINUITY","#EXTINF.*?\\s+.*?1o.*?\\.ts\\s+"]},
{"name":"非凡廣告","hosts":["vip.ffzy","hd.ffzy"],"regex":["#EXT-X-DISCONTINUITY\\r*\\n*#EXTINF:6.666667,[\\s\\S]*?#EXT-X-DISCONTINUITY","#EXTINF.*?\\s+.*?1o.*?\\.ts\\s+"]},
{"name":"火山嗅探","hosts":["huoshan.com"],"regex":["item_id="]},
{"name":"抖音嗅探","hosts":["douyin.com"],"regex":["is_play_url="]}],

"ijk":[
	{"group":"软解码","options":[
			{"category":4,"name":"opensles","value":"0"},
			{"category":4,"name":"overlay-format","value":"842225234"},
			{"category":4,"name":"framedrop","value":"1"},
			{"category":4,"name":"soundtouch","value":"1"},
			{"category":4,"name":"start-on-prepared","value":"1"},
			{"category":1,"name":"http-detect-range-support","value":"0"},
			{"category":1,"name":"fflags","value":"fastseek"},
			{"category":2,"name":"skip_loop_filter","value":"48"},
			{"category":4,"name":"reconnect","value":"1"},
			{"category":4,"name":"enable-accurate-seek","value":"0"},
			{"category":4,"name":"mediacodec","value":"0"},
			{"category":4,"name":"mediacodec-auto-rotate","value":"0"},
			{"category":4,"name":"mediacodec-handle-resolution-change","value":"0"},
			{"category":4,"name":"mediacodec-hevc","value":"0"},
			{"category":1,"name":"dns_cache_timeout","value":"600000000"}
		]},
		{"group":"硬解码","options":[
			{"category":4,"name":"opensles","value":"0"},
			{"category":4,"name":"overlay-format","value":"842225234"},
			{"category":4,"name":"framedrop","value":"1"},
			{"category":4,"name":"soundtouch","value":"1"},
			{"category":4,"name":"start-on-prepared","value":"1"},
			{"category":1,"name":"http-detect-range-support","value":"0"},
			{"category":1,"name":"fflags","value":"fastseek"},
			{"category":2,"name":"skip_loop_filter","value":"48"},
			{"category":4,"name":"reconnect","value":"1"},
			{"category":4,"name":"enable-accurate-seek","value":"0"},
			{"category":4,"name":"mediacodec","value":"1"},
			{"category":4,"name":"mediacodec-auto-rotate","value":"1"},
			{"category":4,"name":"mediacodec-handle-resolution-change","value":"1"},
			{"category":4,"name":"mediacodec-hevc","value":"1"},
			{"category":1,"name":"dns_cache_timeout","value":"600000000"}
		]}
	],
"wallpaper":"http://52bsj.vip:82/late",
"warningText": "网上收集免费使用，请勿付费购买",

"ads":["mimg.0c1q0l.cn","www.googletagmanager.com","www.google-analytics.com","mc.usihnbcq.cn","mg.g1mm3d.cn","mscs.svaeuzh.cn","cnzz.hhttm.top","tp.vinuxhome.com","cnzz.mmstat.com","www.baihuillq.com","s23.cnzz.com","z3.cnzz.com","c.cnzz.com","stj.v1vo.top","z12.cnzz.com","img.mosflower.cn","tips.gamevvip.com","ehwe.yhdtns.com","xdn.cqqc3.com","www.jixunkyy.cn","sp.chemacid.cn","hm.baidu.com","s9.cnzz.com","z6.cnzz.com","um.cavuc.com","mav.mavuz.com","wofwk.aoidf3.com","z5.cnzz.com","xc.hubeijieshikj.cn","tj.tianwenhu.com","xg.gars57.cn","k.jinxiuzhilv.com","cdn.bootcss.com","ppl.xunzhuo123.com","xomk.jiangjunmh.top","img.xunzhuo123.com","z1.cnzz.com","s13.cnzz.com","xg.huataisangao.cn","z7.cnzz.com","xg.huataisangao.cn","z2.cnzz.com","s96.cnzz.com","q11.cnzz.com","thy.dacedsfa.cn","xg.whsbpw.cn","s19.cnzz.com","z8.cnzz.com","s4.cnzz.com","f5w.as12df.top","ae01.alicdn.com","www.92424.cn","k.wudejia.com","vivovip.mmszxc.top","qiu.xixiqiu.com","cdnjs.hnfenxun.com","cms.qdwght.com"]
}
