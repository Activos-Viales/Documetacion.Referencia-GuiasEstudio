# matriz.py <spec.md> <pruebas.tsv> <mutantes.log>: una fila por criterio de la spec, con sus pruebas, cómo terminaron y con qué mutante se vieron en rojo.
import re,sys,collections
spec=open(sys.argv[1]).read()
crit=re.findall(r'\*\*(CA-\d+\.\d+)\*\* ((?:\[[UI]\])+)',spec)
tests=collections.defaultdict(list)
for l in open(sys.argv[2]):
    cls,name,out=l.rstrip('\n').split('\t')
    m=re.match(r'CA_(\d+)_(\d+)_',name)
    if m: tests['CA-%s.%s'%m.groups()].append((cls,re.sub(r'\(.*','',name),out))
rojo=collections.defaultdict(set); mut=None
for l in open(sys.argv[3]):
    m=re.match(r'== (M\d+) ',l)
    if m: mut=m.group(1); continue
    m=re.match(r'\s+Failed (CA_(\d+)_(\d+)_\S+)',l)
    if m and mut: rojo['CA-%s.%s'%(m.group(2),m.group(3))].add(mut)
capa={'CodigoDeRutaTests':'U','CodigoDeTramoTests':'U','ConsultarTramosTests':'U','DarDeAltaTramoTests':'U','ReferenciasDeApplicationTests':'U','ReferenciasDelDominioTests':'U','TramoTests':'U','ValidadorDeFormaDelAltaTests':'U',}
print('| Criterio | Clase pedida | Pruebas (clase · método) | Corrida | Vista en rojo |')
print('| --- | --- | --- | --- | --- |')
vacias=0
for c,tag in crit:
    ts=sorted(set(tests.get(c,[])))
    if not ts: vacias+=1
    nom='<br>'.join('%s · `%s` (%s)'%(cl,n,capa.get(cl,'I')) for cl,n,o in ts) or '**VACÍA**'
    res=collections.Counter(o for _,_,o in tests.get(c,[]))
    print('| %s | %s | %s | %s | %s |'%(c,tag,nom,', '.join('%d %s'%(v,k) for k,v in res.items()) or '—',', '.join(sorted(rojo[c])) or '—'))
print('\nfilas: %d; vacías: %d'%(len(crit),vacias),file=sys.stderr)
