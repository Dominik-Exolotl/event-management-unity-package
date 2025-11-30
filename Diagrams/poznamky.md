### útok vlka:
## možné spuštění:
    - systém řekne "přijde vlk", spawnne vlka poblíž ovcí, ovcím dodá behavior tree
    - ovce spotne random vlka, předá signál manažerovi, ten předá ovcím behavior tree

## co po konci
    - momentální sheep_behavior musí být logicky přejmenován na default_sheep_behavior
    - musí zvládnout navracení se z ostatních událostí


### příchod hráče
    - nastane jen když neprobíhá nic důležitějšího
        - možná by se hodil spíš dict
        - vyvolá čistě některá z ovcí, jakmile zahlédne hráče
    - ovce jdou za hráčem
    - berani se snaží fightit s hráčem

### duel beranů
    - spouští manager, pokud se dlouho nic nestalo
    - spouští berani, pokud se k sobě až moc přiblíží

### déšť
    - spouští manager
    - nízká priorita - ovlivní fakt jen ty, co můžou
        - jak vyřešit situaci, kdy by ovce chtěla přejít do defaultu po konci události, ale poté by ji měla převzít jiná akce?
            - možná se podívat do běžících událostí?


#### Tasky
- vytvořit další eventy a chování pro ně
    - wolf attack - vytvořit spawnovací verzi eventu
        - testnout, jestli funguje
        - otestovat, jestli mazání chování (tedy resp. mazání objektů) funguje správně
        - změnit handledNPCs tak, aby zvládlo vyřešit i nově spawnnutá NPC logicky - můžou si je převezmout generické události s vyšší prioritou, v takovém případě je ale potřeba je smazat, jakmile začnou... -- hele asi neřešit, ale spíš uvést do možných rozšíření - řešení nově vzniklých NPC, chování při vzniku, chování vedoucí k zániku
        - vyřešit nenalezení ovcí spawnnutým vlkem
    - vyřešit nenalezení NPC u pevně daných NPC když nejsou esenciální
    - přidat události beranům
        - nejspíš narazím na problém interagování s blackboardem - není v nutných věcech, takže kdyžtak vynechat
    - přidat déšť
    - přidat mega secret událost
- do středy dokončit ty základní eventy
- zkusit vymyslet víc konfliktních událostí, které budou ukazovat funkčnost
    - chování určitých NPC může být ovlivněno, jiných ne, ty mohou zase vyvolat událost, která změní chování původních
        - déšť
    - Událost, která má spoustu neesenciálních NPC, kteří mají událost s vyšší prioritou
        - mega secret událost
    - Událost, která se po odebrání esenciálního NPC ruší
        - wolf attack
    - Generická událost
        - námluvy
    - Spawnovací událost, která spawnu esenciální NPC
- vymyslet jak to prezentovat
    - natočit screen capture
- spawnovací události
    - spawnovací generické události
    - nešlo by z nich přece jen udělat interface
- podstrom pro žádání o události (sdílitelné mezi všemi stromy pro dané NPC)
- extrémní casey - brutálně moc NPCček, hodně stád s vlastními manažery (nice to have)

- přílohy se nemusí psát, ale musí se odevzdat do odevzdávárny / archivu
    - video dema
    - hratelné demo
    - readme.md s ovládáním a seznamem (potenciálně popisem) událostí
    - balíček
    - česká a anglická anotace

- napsat si strukturu práce, o čem kde psát, v jakém pořadí
    - co zmínit

- do práce zahrnout více možných řešení (od Jirky např. útěk stáda - hardcodovat 2 události, použít generické s nějakou podmínkou, úplně pozměnit, kdo vyvolává - třeba víc manažerů)
- zmínit tam ty možné rozšíření - hierarchie manažerů, přidávání časování (jak často daný event reevaluovat)
- zmínit i věci, které se nestihli - dvoustranný set, serializovatelný set

#### Legit just poznámky
- jak na úrovni GO zajistit, aby Event předal manažerovi správné
- Řešení otázky hledání NPC odpovídajících nějakému predikátu:
    - NPC jsou ve specifickém NPC layeru pro kolize
    - v rámci predikátu využiju Physics.OverlapSphere s nějakou vzdáleností, a ty uvnitř projdu0
- instanciování eventů actually nebude probíhat ve stylu Prefab -> GO ve scéně, ale GO ve scéně -> kopie GO ve scéně s jinými atributy