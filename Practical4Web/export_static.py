import re, urllib.request, os, shutil, json
B='http://localhost:5191'; OUT='/home/user/Aruzhan-claude/Practical4Site'
SRC='/home/user/Aruzhan-claude/Practical4Web/Practical4Web/'
shutil.rmtree(OUT,ignore_errors=True); os.makedirs(OUT+'/css'); os.makedirs(OUT+'/js')
names={'/':'index','/Patients':'patients','/Task1':'task1','/Task2':'task2','/Task3':'task3','/Task4':'task4','/Requirements':'requirements'}
import sys; sys.path.insert(0,'')
seed=[{'name':n,'doctor':d} for n,d in [("Алиев Нұрлан","Серік дәрігер"),("Сейітова Айгүл","Қасымова дәрігер"),("Омаров Данияр","Қасымова дәрігер"),("Мұратова Әлия","Ахметов дәрігер"),("Беков Арман","Серік дәрігер")]]
SEARCH='<meta name="claude:search" content="Multi-page website for a C# LINQ practical work on clinic doctors workload. Each task page has Run buttons that execute the query and animate the result: console log, doctor cards, crowns, threshold line and podium. Also a patient list and a requirements checklist, in a teal and coral medical dashboard style.">'
def fix(h):
    h=h.replace('</title>','</title>\n    '+SEARCH,1)
    h=re.sub(r'href="/css/site\.css\?v=[^"]*"','href="css/site.css"',h)
    h=re.sub(r'src="/js/site\.js\?v=[^"]*"','src="js/site.js"',h)
    h=h.replace('<script src="js/site.js"','<script>window.SEED='+json.dumps(seed,ensure_ascii=False)+';</script>\n    <script src="js/site.js"')
    h=re.sub(r'href="(/[A-Za-z0-9]*)"',lambda m:'href="%s.html"'%names[m.group(1)] if m.group(1) in names else m.group(0),h)
    # server-only forms removed in static version
    h=re.sub(r'<form method="post"[^>]*class="reg server-only".*?</form>','<div class="static-note">Бұл — сайттың HTML нұсқасы. Пациент тіркеу және C# серверінде орындау Visual Studio жобасында (F5) жұмыс істейді; мұнда ▶ Орындау батырмасы сол сұраныстың браузердегі баламасын іске қосады.</div>',h,flags=re.S)
    h=re.sub(r'<form method="post"[^>]*class="del server-only">.*?</form>','',h,flags=re.S)
    h=h.replace('C# LINQ сұранысы серверде орындалып','LINQ сұранысы орындалып')
    return h
get=lambda u:urllib.request.urlopen(B+u).read().decode('utf-8')
for u,n in names.items(): open(f'{OUT}/{n}.html','w',encoding='utf-8').write(fix(get(u)))
shutil.copy(SRC+'wwwroot/css/site.css',OUT+'/css/site.css')
shutil.copy(SRC+'wwwroot/js/site.js',OUT+'/js/site.js')
print(sorted(os.listdir(OUT)))
