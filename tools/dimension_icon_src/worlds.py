"""Stage silhouettes drawn at 64 logical pixels. Coordinates use the top-left origin."""
from math import cos, sin, pi
from sprite_art import WHITE


def embryo(p):
    # A molten star in a violet shell. The orbit passes behind the upper limb.
    def orbit(start, end, radius):
        return [(round(30 + radius*cos(t) + 4*sin(t)), round(29 - 14*cos(t) + 8*sin(t)))
                for i in range(start, end+1) for t in [pi*i/64]]
    p.line('#7650ed', 3, *orbit(64, 128, 26))
    p.line('#f19cff', 1, *orbit(75, 121, 26))
    for x,y,r,color in [(30,29,20,'#7342bd'), (30,28,19,'#f3a8ff'), (30,29,18,'#ad5df5'),
                        (30,30,17,'#683de0'), (29,29,15,'#432791'), (29,28,13,'#251954')]:
        p.oval(color,x,y,r,r)
    p.line(WHITE,2,(12,25),(14,20),(20,14),(26,11),(31,11))
    p.line('#e691fc',2,(14,28),(14,31),(17,35),(22,38))
    p.line('#fe77e2',2,(43,20),(46,27),(45,32),(41,38))
    p.line('#9569ff',2,(22,20),(27,17),(33,17),(38,20))
    p.line('#ab5df0',1,(34,14),(38,15),(41,18))
    for r,c in [(10,'#6128c4'),(8,'#a835e6'),(6,'#f268ef'),(4,'#ffcff3')]:
        p.oval(c,29,27,r,r)
    p.poly(WHITE,(29,13),(32,23),(42,27),(32,30),(29,39),(26,30),(16,27),(26,24))
    p.line('#492e8d',5,*orbit(0,64,26))
    p.line('#fb82dd',3,*orbit(0,64,26))
    p.line('#ffe4fc',2,*orbit(3,58,26))
    p.line('#ffb7f8',1,*orbit(10,48,28))
    p.star(9,17,3,'#ffdb92'); p.star(45,8,3,'#f091ff'); p.star(20,52,3,'#b28aff')
    p.rect('#f288ff',12,49,2,2); p.rect('#fff1b6',52,25,2,2)


def projection(p):
    # An open arch with a light well, stepped plinth and suspended keystone.
    for r,top,bottom,c in [(19,6,43,'#3558a7'),(17,7,42,'#84eeff'),(15,10,42,'#269cca'),
                           (13,12,42,'#172d64'),(11,14,42,'#2482be'),(9,16,42,'#12407e')]:
        p.oval(c,29,25,r,25-top)
        p.rect(c,29-r,25,2*r+1,bottom-24)
    for i,c in enumerate(['#1264a0','#188aca','#16b9da','#42e9ec','#a4ffff']):
        p.rect(c,20,31+2*i,19,11-2*i)
    p.poly('#6df9ff',(24,40),(29,21),(34,40))
    p.poly(WHITE,(27,42),(29,25),(31,42))
    p.poly('#d5ffff',(29,17),(34,25),(29,33),(24,25))
    p.poly('#4caffc',(29,20),(31,25),(29,29),(27,25))
    for x in (9,42):
        p.rect('#16305e',x,23,8,22)
        p.rect('#4daadd',x+1,24,5,18)
        p.rect('#b5ffff',x+1,24,2,14)
        p.rect('#205092',x+4,27,2,12)
        for y in (21,38):
            p.rect('#184c86',x-1,y,10,5); p.rect('#61edfc',x-1,y,9,3)
            p.rect('#e3fff6',x-1,y,6,1)
        p.rect('#205092',x+1,31,5,1)
    for pts in [((12,16),(18,19)),((17,10),(21,16)),((41,10),(37,16)),((46,16),(40,19))]:
        p.line('#1c5487',2,*pts)
    p.line(WHITE,2,(12,18),(15,13),(20,9),(24,8))
    p.poly('#123465',(22,9),(29,2),(36,9),(29,17))
    p.poly('#fff1ae',(24,9),(29,4),(34,9),(29,15))
    p.poly('#f09a4b',(29,7),(32,9),(29,13),(26,9))
    p.star(29,8,2)
    for i in range(3):
        left, y = 7+3*i, 42+4*i
        p.rect('#273b80',left,y,46-6*i,5); p.rect('#4cbfdc',left,y,45-6*i,2)
        p.rect('#c3fff9',left,y,26-3*i,1); p.rect('#79faff',20-2*i,y,18+4*i,2)
    p.star(52,16,3,'#a1ffff'); p.star(6,31,3,'#46eefa'); p.star(39,5,1)
    p.rect('#83e4ff',52,29,2,5); p.rect('#47baff',5,23,2,3)


def solidified(p):
    # Faceted rock, twin streams, a sunlit tree and a few loose orbiting rocks.
    p.poly('#452955',(4,32),(54,32),(47,44),(40,45),(32,56),(27,59),(12,44))
    p.poly('#9c5150',(6,33),(20,36),(25,53),(16,47))
    p.poly('#e58743',(6,33),(15,36),(16,44),(11,40))
    p.poly('#c56843',(19,39),(31,39),(27,56))
    p.poly('#69364d',(32,39),(47,36),(41,44),(31,54))
    p.poly('#b55c42',(36,38),(44,36),(37,44))
    p.line('#ffc867',2,(7,34),(12,39),(14,39)); p.rect('#ffac50',21,40,2,4)
    p.oval('#a35c31',29,32,25,8); p.oval('#fbaa39',29,31,25,7)
    p.oval('#578743',29,30,24,7); p.oval('#b7ce42',28,29,22,6)
    p.oval('#ffdf56',28,28,17,4)
    p.poly('#36b8cf',(14,34),(21,30),(33,30),(32,32),(22,33),(20,35),(19,50),(16,45))
    p.line('#a3ffff',2,(26,31),(21,32),(16,35),(17,45)); p.rect(WHITE,15,35,2,5)
    p.rect('#78eff3',18,51,1,3); p.rect('#78ebfa',13,44,1,3)
    p.poly('#76354a',(19,30),(26,25),(25,17),(18,13),(29,17),(33,14),(42,14),(32,21),(32,26),(39,30))
    p.line('#ce6221',3,(25,28),(29,25),(29,17)); p.line('#ffe478',1,(24,28),(27,25),(27,21))
    p.line('#85442a',2,(30,26),(40,24),(43,18)); p.line('#8d4828',2,(27,24),(19,23),(15,18))
    for x,y,w,h in [(39,17,9,5),(16,18,8,5),(35,12,10,6),(21,12,9,6),(30,9,8,6),(26,16,7,4)]:
        p.oval('#a4472c',x,y,w,h); p.oval('#ef7e1c',x-1,y-1,w-1,h-1)
        p.oval('#ffc229',x-2,y-2,w-2,h-2)
        p.rect('#fff075',x-5,y-4,6,3); p.rect('#ffdf45',x-2,y-3,6,3)
        p.rect('#ffd52e',x+3,y-2,3,4); p.rect('#e5711f',x-2,y+1,4,3)
        p.rect('#ffad21',x-4,y,4,3); p.rect('#faaa24',x-7,y-2,3,3)
        p.rect('#fff080',x-3,y-5,4,2); p.rect(WHITE,x-5,y-4,3,1); p.rect('#ffdf43',x+2,y,2,2)
    for x,y in [(13,19),(33,18),(24,14),(43,18),(27,9),(19,21),(37,13)]:
        p.rect('#ffda31',x,y,2,2)
    for x,y in [(11,27),(43,27),(34,31),(20,26),(8,30)]:
        p.rect('#628731',x,y,3,2); p.rect('#fff48c',x,y-1,2,2)
    p.star(48,9,3,'#ffef99'); p.star(7,23,2); p.star(38,25,2)
    p.poly('#ae6946',(6,41),(11,42),(10,47)); p.rect('#f3ba49',6,41,5,2)
    p.rect('#f3ba49',52,22,3,2); p.rect('#e57f43',34,55,2,2)
