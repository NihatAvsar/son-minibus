const canvas=document.querySelector('canvas'), ctx=canvas.getContext('2d')
let c=ctx,t=0,seed=4
const rnd=()=> (seed=Math.imul(seed,1664525)+1013904223>>>0)/4294967296
function rect(x,y,w,h,color){c.fillStyle=color;c.fillRect(Math.floor(x),Math.floor(y),Math.ceil(w),Math.ceil(h))}
function dot(x,y,r,color){c.fillStyle=color;c.beginPath();c.arc(x|0,y|0,r,0,7);c.fill()}
function line(x,y,u,v,color,w=1){let n=Math.max(Math.abs(u-x),Math.abs(v-y),1);for(let i=0;i<=n;i++)rect(x+i*(u-x)/n,y+i*(v-y)/n,w,w,color)}
function glow(x,y,r,col){let g=c.createRadialGradient(x,y,0,x,y,r);g.addColorStop(0,col);g.addColorStop(1,'transparent');rect(x-r,y-r,r*2,r*2,g)}
function label(s,x,y,size=8,col='#ffdfa0',align='center'){c.font='bold '+size+'px Consolas, monospace';c.textAlign=align;c.fillStyle=col;c.fillText(s,x|0,y|0)}
function gradient(a,b,top,h){let g=c.createLinearGradient(0,top,0,top+h);g.addColorStop(0,a);g.addColorStop(1,b);rect(0,top,640,h,g)}
const ink='#091422',metal='#365064',cream='#ffdda0'
function skyline(n,odd){
 gradient(odd?'#191931':'#08152d',odd?'#a34b59':'#be7964',0,155)
 for(let i=0;i<135;i++)rect(rnd()*640,rnd()*100,1,1,'#fee6c383')
 glow(478,56,60,'#ffeebe58');dot(478,56,16,'#ffefc5');dot(482,53,14,'#ffdfb4')
 for(let i=0;i<48;i++)rect(rnd()*670-40,45+rnd()*65,rnd()*96,1+rnd()*3,'#43436052')
 for(let j=0;j<3;j++)for(let x=0;x<640;x+=3){
 let h=91+j*13+Math.sin(x*.036+3*j+n)*9+Math.cos(x*.077+j)*4+rnd()*2
 rect(x,h,3,175-h,['#504763','#303956','#202c46'][j])}
 for(let i=0;i<52;i++){let x=rnd()*645,y=104+rnd()*36
 rect(x,y,26,57,'#18283e');rect(x+3,y-4,9,7,'#19253a')
 for(let j=0;j<12;j++)rect(x+(j%4)*6+2,y+3+6*(j>>2),3,3,rnd()<.26?'#dc9868':'#27394d')}
 for(let i=0;i<105;i++){let x=rnd()*640;rect(x,144-rnd()*17,2+rnd()*6,37,'#0e202e')}
 for(let x=-24;x<660;x+=157){
 rect(x,61,4,116,ink);rect(x-10,68,23,3,ink)
 for(let j=0;j<3;j++)for(let i=0;i<157;i++)rect(x+i,63+j*5+Math.sin(i/157*Math.PI)*(11+j*3),1,1,ink)}
}
function road(){
 gradient('#343950','#111e30',169,191)
 for(let i=0;i<2200;i++)rect(rnd()*640,178+rnd()*182,rnd()*9,1,rnd()<.5?'#09132140':'#95acbf1a')
 for(let j=0;j<4;j++)for(let i=0;i<230;i++){let y=rnd()*160
 rect([96,208,426,533][j]+(rnd()-.5)*(21+y*.51),193+y,rnd()*13,1,['#f3985545','#fbcb763f','#e89c6346','#70dfd333'][j])}
 rect(0,162,640,40,'#495060')
 for(let i=0;i<4;i++)for(let j=-1;j<26;j++){let x=j*26+(i%2)*13
 rect(x,162+9*i,25,8,rnd()<.5?'#383f51':'#414858')}
 rect(0,198,640,4,ink);rect(0,196,640,2,'#81736d')
 for(let j=0;j<640;j+=43)rect(j,295,23,2,'#9895a063')
}
function tree(x,y,h,fg=false){
 rect(x-4,y-h,9,h,ink);rect(x-2,y-h,3,h,'#392c35')
 for(let i=0;i<8;i++)line(x,y-h*.4,x+rnd()*49-24,y-h,ink,3)
 for(let j=0;j<44;j++){
 let a=rnd()*6.28,r=rnd()*34,X=x+Math.cos(a)*r,Y=y-h+Math.sin(a)*r*.64
 let col=fg?'#081321':Y<y-h?'#1c4043':'#102939'
 for(let k=0;k<12;k++)rect(X+rnd()*19-12,Y+rnd()*12-6,5+rnd()*8,5,col)
 for(let k=0;k<8;k++)rect(X+rnd()*18-9,Y+rnd()*11-8,3,2,fg?'#0e1e29':rnd()<.2?'#506449':'#24504c')
 }}
function lamp(x,y){
 rect(x,y-100,4,100,ink);rect(x+1,y-98,1,90,metal);rect(x-3,y-9,10,9,ink)
 line(x+1,y-98,x+15,y-110,ink,3);rect(x+15,y-110,19,3,ink)
 rect(x+20,y-107,14,3,'#fff2a9')
 for(let i=0;i<105;i++)rect(x+20-i*.36,y-104+i,14+i*.72,1,'#ffd27a0a')
 glow(x+27,y-104,52,'#ffb85497');glow(x+27,y-104,15,'#ffe997c9');glow(x+27,y,50,'#ffaa562c')
}
function shop(x,name,n){
 rect(x-6,167,160,10,'#0c162b80')
 rect(x,104,147,66,ink);rect(x+3,112,141,55,'#673f3a')
 for(let i=0;i<9;i++)rect(x+3,114+i*6,142,1,'#4d3030')
 for(let k=0;k<4;k++){
 let X=x+9+k*32;rect(X,121,31,39,ink);rect(X+2,123,27,34,n===4?'#acd4c6':'#ed9653')
 rect(X+3,124,24,16,'#ffe2a2');rect(X+3,125,24,5,'#f6ba70')
 for(let j=0;j<9;j++)rect(X+2+rnd()*24,152-rnd()*9,3,9,['#8b4431','#58343a','#c46d37'][j%3])
 rect(X+14,122,2,36,'#512f32');rect(X,140,31,2,'#512f32')}
 rect(x-6,154,118,5,'#b56c42');rect(x-6,158,118,3,ink)
 for(let i=0;i<16;i++)rect(x-6+i*10,110,10,12,i%2?'#a54337':'#eaa35c')
 for(let i=0;i<20;i++)rect(x-i*.28,91+i,147+i*.58,1,i%4?'#364456':'#566075')
 rect(x+16,91,114,20,ink);rect(x+18,93,110,16,'#833938')
 label(name,x+73,105,10,'#ffe5a3');glow(x+71,142,94,'#ff8b3944')
 for(let j=0;j<2;j++){rect(x+17+j*26,165,13,4,'#c35135');rect(x+18+j*26,169,2,8,ink);rect(x+27+j*26,169,2,8,ink)}
}
function shelter(x,y,name){
 rect(x,y-52,111,51,'#112134bd')
 for(let i=0;i<3;i++){rect(x+3+i*36,y-50,33,38,'#42607090');line(x+8+i*36,y-29,x+24+i*36,y-46,'#94b6bc39',2)}
 rect(x-6,y-57,124,7,ink);rect(x-5,y-57,122,2,'#648995')
 rect(x+10,y-50,91,2,'#ffd9a5')
 for(let a of [0,106])rect(x+a,y-51,5,52,ink)
 rect(x+17,y-14,75,4,'#9b563b');rect(x+20,y-10,4,10,ink);rect(x+83,y-10,4,10,ink)
 rect(x+8,y-71,95,15,ink);label(name,x+55,y-60,9);glow(x+55,y-50,47,'#ffbc6535')
}
const places=['Eski Garaj','Çınaraltı','Taş Köprü','Salı Pazarı','Devlet Hastanesi','Eski Dönüş Cebi']
const shops=['GAR KIRAATHANESİ','ÇINAR BÜFE','KÖPRÜ GİŞESİ','SALİH MANAV','NÖBETÇİ ECZANE','ESKİ DEPO']
function backdrop(n,odd){
 seed=n*19+9;skyline(n,odd);road()
 if(n===4){
  rect(286,50,326,112,'#182c3d');rect(294,55,312,109,'#477079')
  for(let j=0;j<3;j++)for(let i=0;i<14;i++){
   let x=302+i*21,y=64+j*27
   rect(x,y,17,21,ink);rect(x+2,y+2,13,16,rnd()<.52?'#aee8d5':'#294659')
   rect(x+8,y,1,21,metal);rect(x,y+5,16,1,metal)
  }
  rect(382,41,162,23,ink);label('DEVLET HASTANESİ',463,54,8,'#bcffef')
  glow(490,102,112,'#84ffeb3a')
 }
 if(n===3){
  rect(542,50,17,57,ink);rect(544,52,13,54,'#ba6542')
  for(let j=0;j<6;j++)rect(544,55+j*7,13,2,'#713c35')
  rect(540,49,21,5,ink)
  for(let j=0;j<6;j++)rect(547+j*4,43-j*5,10+j*6,8,'#dab9ad33')
 }
 if(n===2||n===5){for(let i=0;i<10;i++){rect(421+i*24,138,6,31,ink);rect(418+i*24,141,28,3,'#637384')}}
 else shop(463,['EMANET','SAATÇİ','', 'FIRIN','ACİL',''][n],n)
 tree(21,172,82);shop(51,shops[n],n);tree(246,166,n===1?92:65);tree(606,179,83)
 shelter(278,173,n===3?'':places[n].toLocaleUpperCase('tr'))
 if(n===3){
  rect(285,101,98,17,'#232e3a');rect(292,108,3,3,cream);rect(373,108,3,3,cream)
  rect(311,170,5,3,cream);rect(351,170,5,3,cream)
  for(let i=0;i<12;i++){
   let x=44+i*14,y=122+Math.sin(i*.59)*4
   rect(x,109,14,15,i%2?'#b73d3d':'#fff0c2')
   rect(x,124,14,4,i%2?'#812a32':'#e2b87c')
   rect(x+6,128,1,9,ink);dot(x+6,y+14,2,'#fff4ad')
   glow(x+6,y+14,13,'#ffb7338a')
  }
  for(let k=0;k<4;k++){
   let x=48+k*35
   rect(x,149,34,24,'#56303a')
   for(let a=0;a<14;a++)dot(x+4+rnd()*24,146+rnd()*9,3,k%2?'#f6952b':'#da5331')
   rect(x+1,156,32,6,'#c57b4e');rect(x+1,164,32,6,'#ac6540')
  }
 }
 lamp(184,181);lamp(435,178)
 for(let x of [35,400,560]){
 rect(x,151,3,24,ink);rect(x-6,138,17,16,ink);rect(x-4,140,13,12,'#30777a');label('07',x+2,149,8)}
 for(let j=0;j<12;j++){let x=477+j%4*13,y=170-(j>>2)*8
 rect(x,y,12,7,'#a17754');rect(x,y+2,12,2,'#503b36');rect(x+3,y-2,3,3,'#f18d3a')}
}
function bus(x,y,drive=false){
 c.save();c.translate(Math.floor(x),Math.floor(y))
 rect(-77,-8,155,11,'#060e1ed9')
 for(let i=0;i<25;i++)rect(-77+i*.6,-4+i,155-i,1,'#1117254a')
 for(let X of [-49,47]){dot(X,-9,12,'#080f18');dot(X,-9,7,'#516071');dot(X,-9,4,'#202935');rect(X-3,-14,5,1,cream)}
 let off=drive?Math.round(Math.sin(t*27)*.6):0;c.translate(0,off)
 rect(-76,-67,127,54,ink);rect(-71,-72,114,6,ink);rect(-73,-66,126,49,'#c6ad86')
 for(let i=0;i<21;i++)rect(42+i*.78,-65+i,12,1,ink)
 rect(-73,-65,120,6,'#ffe4ad');rect(-70,-70,112,6,'#ddcfaa')
 for(let i=0;i<4;i++)rect(-62,-69+i*2,93,1,'#b5a687')
 rect(-75,-39,150,25,ink);rect(-73,-40,145,22,'#e6c18b')
 rect(51,-41,12,10,'#c5a777')
 rect(-73,-34,145,10,'#166063');rect(-73,-34,145,2,'#52aaa0');rect(-73,-23,145,2,'#895342')
 for(let i=0;i<5;i++){
 let X=-70+i*24;rect(X,-59,23,23,ink);rect(X+2,-57,19,18,'#273747')
 rect(X+2,-57,19,4,'#405563');rect(X+2,-57,19,1,'#ffcc80')
 rect(X+3,-45,7,7,'#101c2a');line(X+9,-40,X+18,-55,'#517078',2)
 if(i<4&&typeof state!=='undefined'&&state?.onboard?.[i]){dot(X+12,-47,5,ink);rect(X+7,-42,10,4,ink)}
 }
 for(let i=0;i<20;i++)rect(50+i*.74,-60+i,4,1,'#64858b')
 rect(0,-59,2,41,ink);rect(23,-59,2,41,ink);rect(17,-32,5,2,ink)
 rect(-54,-34,33,10,'#13303a');label('HAT 07',-37,-26,7)
 rect(-14,-67,43,8,ink);label('OSMANİYE',7,-61,6)
 rect(53,-47,7,10,ink);rect(54,-46,5,6,'#7a837c')
 rect(62,-32,10,7,cream);rect(-75,-31,5,10,'#ff573e')
 rect(61,-19,16,4,'#75848a');rect(-76,-19,12,4,'#75848a')
 for(let i=0;i<150;i++)rect(72+i,-30-i*.05,1,6+i*.4,'#ffe19d1c')
 glow(71,-28,35,'#ffcd729e');glow(-73,-24,24,'#ff3215a3')
 for(let i=0;i<16;i++)rect(-75+Math.sin(i)*5,i*2,8,1,'#ff503152')
 c.restore()
}
