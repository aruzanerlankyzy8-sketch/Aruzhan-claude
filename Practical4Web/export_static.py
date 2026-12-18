import re, urllib.request, os, shutil
B='http://localhost:5191'; OUT='/home/user/Aruzhan-claude/Practical4Site'
shutil.rmtree(OUT,ignore_errors=True); os.makedirs(OUT+'/css')
names={'/':'index','/Patients':'patients','/Task1':'task1','/Task2':'task2','/Task3':'task3','/Task4':'task4','/Requirements':'requirements'}
def fix(h):
    h=re.sub(r'href="/css/site\.css\?v=[^"]*"','href="css/site.css"',h)
    def lk(m):
        p=m.group(1); return 'href="%s.html"'%names[p] if p in names else m.group(0)
    h=re.sub(r'href="(/[A-Za-z0-9]*)"',lk,h)
    h=re.sub(r'<form method="get" class="dial">','<div class="dial">',h)
    h=re.sub(r'<button type="submit" name="min" value="(\d)" class="(on|)">([^<]*)</button>',
             lambda m:'<a class="dbtn %s" href="%s.html">%s</a>'%(m.group(2),'task3' if m.group(1)=='2' else 'task3-'+m.group(1),m.group(3)),h)
    h=h.replace('</form>','</div>',1) if 'class="dial"' in h else h
    h=re.sub(r'<a class="?"? ?href="task3\.html">Тапсырмадағы[^<]*</a>','',h)
    return h
get=lambda u:urllib.request.urlopen(B+u).read().decode('utf-8')
for u,n in names.items(): open(f'{OUT}/{n}.html','w',encoding='utf-8').write(fix(get(u)))
for i in (0,1,3):
    h=fix(get(f'/Task3?min={i}')); open(f'{OUT}/task3-{i}.html','w',encoding='utf-8').write(h)
css=open('/home/user/Aruzhan-claude/Practical4Web/Practical4Web/wwwroot/css/site.css',encoding='utf-8').read()
css=css.replace('.dial button{','.dial button,.dial .dbtn{display:inline-grid;place-items:center;text-decoration:none;').replace('.dial button.on{','.dial button.on,.dial .dbtn.on{')
open(OUT+'/css/site.css','w',encoding='utf-8').write(css)
print(os.listdir(OUT))
