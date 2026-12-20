// Run from the project root with Node 24+. Deterministic pixel renderer.
const args = process.argv.slice(2)
if (args.length > 1 || (args.length === 1 && args[0] !== '--check')) {
  console.error('Usage: node Tools/atlas.js [--check]')
  process.exit(2)
}
const fs=require("fs"),z=require("zlib"),W=1280,H=2520,buf=Buffer.alloc((W*4+1)*H)
let X=0,Y=0,S=1,stack=[],style,arc,cache={}
function color(s){if(typeof s!='string')return s;if(s==='transparent')return null;if(cache[s])return cache[s]
let n=parseInt(s.slice(1),16);return cache[s]=s.length===9?[n>>>24,n>>>16&255,n>>>8&255,(n&255)/255]:[n>>>16&255,n>>>8&255,n&255,1]}
function pix(x,y,col){if(x<0||x>=W||y<0||y>=H||(X===0&&x>=640)||(X===640&&x<640))return
let i=(y|0)*(W*4+1)+1+(x|0)*4,a=col[3],b=(1-a)*buf[i+3]/255
for(let j=0;j<3;j++)buf[i+j]=(col[j]*a+buf[i+j]*b)/(a+b)
buf[i+3]=Math.round((a+b)*255)}
function grad(f){let a,b;return{addColorStop(i,s){if(i)b=color(s);else a=color(s)},at(x,y){let k=Math.max(0,Math.min(1,f(x,y)));return b?a.map((v,i)=>v+(b[i]-v)*k):[...a.slice(0,3),a[3]*(1-k)]}}}
const letters="ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789ÇĞİÖŞÜ".split("")
const glyphs='2d7dd 6d6de 70987 6dbde 71e97 71e94 709b7 5d7dd 72227 11152 5d655 44447 57755 57775 75557 75744 75577 75765 74717 72222 55557 55552 55775 55255 55222 71247 75557 26227 71747 71717 55711 74717 74757 71111 75757 75717 74472 27457 20222 27557 74712 20557'.replace('2d7dd 6d6de 70987 6dbde 71e97 71e94 709b7 5d7dd','25755 65656 74447 65556 74647 74644 74557 55755').split(' ')
const surface={getContext(){return this},save(){stack.push([X,Y,S])},restore(){[X,Y,S]=stack.pop()},translate(x,y){X+=x*S;Y+=y},scale(x){S*=x},
createRadialGradient(x,y,_,a,b,r){return grad((i,j)=>Math.hypot(i-x,j-y)/r)},
createLinearGradient(x,y,a,b){return grad((i,j)=>(j-y)/(b-y))},
fillRect(x,y,w,h){let col=color(this.fillStyle);for(let j=y;j<y+h;j++)for(let i=x;i<x+w;i++)pix(X+i*S,Y+j,col.at instanceof Function&&!Array.isArray(col)?col.at(i,j):col)},
beginPath(){},arc(...a){arc=a},fill(){let[x,y,r]=arc;for(let i=-r;i<=r;i++)for(let j=-r;j<=r;j++)if(i*i+j*j<=r*r)pix(X+S*(x+i),Y+y+j,color(this.fillStyle))},
fillText(s,x,y){let size=parseInt(this.font.split(" ")[1])>=9&&s.length<13?2:1
for(let k=0;k<s.length;k++){let g=glyphs[letters.indexOf(s[k])];if(!g)continue
for(let i=0;i<5;i++)for(let j=0;j<3;j++)if(g[i]&(4>>j))this.fillRect(x+(k*4+j-s.length*2)*size,y-5*size+i*size,size,size)}}}
const document={querySelector:()=>surface}
eval(fs.readFileSync('Tools/art.js','utf8')+'\n'+fs.readFileSync('Tools/render.html','utf8').split('<script>')[1].split('</script>')[0])
function be(v){let a=Buffer.alloc(4);a.writeUInt32BE(v);return a}
function chunk(n,d){let a=Buffer.concat([Buffer.from(n),d]);return Buffer.concat([be(d.length),a,be(z.crc32(a))])}
const atlas = 'Assets/Resources/Atlas.bytes'
const signature = Buffer.from('89504e470d0a1a0a', 'hex')
const header = Buffer.concat([be(W), be(H), Buffer.from([8, 6, 0, 0, 0])])

// Compare decoded scanlines rather than compressed bytes; zlib versions can
// emit different streams for identical pixels.
function readScanlines(png) {
  if (!png.subarray(0, 8).equals(signature)) throw new Error('invalid PNG signature')
  let offset = 8
  const pieces = []
  let sawHeader = false
  while (offset + 12 <= png.length) {
    const size = png.readUInt32BE(offset)
    const end = offset + 8 + size
    if (end + 4 > png.length) throw new Error('truncated PNG chunk')
    const name = png.toString('ascii', offset + 4, offset + 8)
    const data = png.subarray(offset + 8, end)
    if (z.crc32(png.subarray(offset + 4, end)) !== png.readUInt32BE(end)) {
      throw new Error(`invalid ${name} checksum`)
    }
    if (!sawHeader) {
      if (name !== 'IHDR' || !data.equals(header)) throw new Error('unexpected atlas format or dimensions')
      sawHeader = true
    } else if (name === 'IDAT') {
      pieces.push(data)
    } else if (name === 'IEND' && size === 0 && pieces.length && end + 4 === png.length) {
      return z.inflateSync(Buffer.concat(pieces), { maxOutputLength: buf.length })
    } else {
      throw new Error(`unexpected ${name} chunk`)
    }
    offset = end + 4
  }
  throw new Error('missing IEND chunk')
}

if (args[0] === '--check') {
  try {
    if (!readScanlines(fs.readFileSync(atlas)).equals(buf)) {
      throw new Error('rendered pixels differ from the committed atlas')
    }
    console.log(`Atlas OK: ${W}x${H}, matches the renderer.`)
  } catch (error) {
    console.error(`Atlas check failed: ${error.message}. Regenerate with: node Tools/atlas.js`)
    process.exitCode = 1
  }
} else {
  fs.writeFileSync(atlas, Buffer.concat([
    signature, chunk('IHDR', header), chunk('IDAT', z.deflateSync(buf)),
    chunk('IEND', Buffer.alloc(0))
  ]))
}
