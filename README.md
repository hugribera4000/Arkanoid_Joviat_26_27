# Arkanoid

## Controls

- Mou la pala amb `A`/`D` o les fletxes.
- La pilota surt automàticament quan comença la partida i després de perdre una vida.
- Després de perdre totes les pilotes d'una vida, la següent surt automàticament.
- Des de la pantalla de final de partida, prem `R` o fes clic per tornar al menú.

## Puntuació

- Cada impacte que danya un brick suma 10 punts per nivell.
- Destruir un brick suma 20 punts addicionals per nivell.
- El marcador conserva puntuació, vides i nivell durant la partida; el millor resultat es desa localment i es manté en tancar el joc.
- Una partida nova comença amb 0 punts, 3 vides i el nivell 1.

## Bricks i nivells

Els bricks taronges es trenquen amb un impacte. Els blaus i liles necessiten diversos impactes; el color canvia quan reben dany. En completar un nivell apareix l'opció de continuar. Cada nivell afegeix files de bricks (fins a 8) i augmenta progressivament la proporció i la resistència dels bricks reforçats.

## Power-ups

Un brick destruït pot deixar caure un power-up (25% de probabilitat). Cal atrapar-lo amb la pala; si surt per sota o pels costats del camp, desapareix sense efecte.

- **Multibola (`M`)**: afegeix 2 pilotes; només es perd una vida quan cau l'última.
- **Vida extra (`+`)**: afegeix una vida.
- **Pala ampliada (`P`)**: amplia la pala un 50% durant 12 segons.
- **Pilota perforant (`B`)**: durant 12 segons, les pilotes travessen i danyen els bricks sense rebotar-hi; encara reboten a la pala i als límits.

Recollir un power-up temporal que ja està actiu reinicia el seu temporitzador a 12 segons. La multibola i la vida extra s'apliquen immediatament i no tenen temporitzador.

## So

Els rebots, els impactes i la destrucció de bricks, la recollida de power-ups i la pèrdua de vida tenen efectes generats pel joc i reproduïts a volum reduït. No calen fitxers d'àudio externs.
