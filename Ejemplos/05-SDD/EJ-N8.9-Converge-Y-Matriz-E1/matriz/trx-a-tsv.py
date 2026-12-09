# trx-a-tsv.py <carpeta con .trx> > pruebas.tsv: una línea por caso corrido (clase, método, resultado), separada por tabuladores.
import glob,sys,xml.etree.ElementTree as ET
ns={'t':'http://microsoft.com/schemas/VisualStudio/TeamTest/2010'}
for f in sorted(glob.glob(sys.argv[1]+'/*.trx')):
    r=ET.parse(f).getroot()
    clase={d.get('id'):d.find('t:TestMethod',ns).get('className').split('.')[-1] for d in r.iterfind('.//t:UnitTest',ns)}
    for u in r.iterfind('.//t:UnitTestResult',ns):
        print(clase[u.get('testId')],u.get('testName'),u.get('outcome'),sep='\t')
