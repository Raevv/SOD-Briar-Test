# Briar : table des sons (events Wwise -> dossiers extraits)

Généré le 2026-12-13. Sons : `assets-source/sfx/sounds/<ID event>/<ID conteneur>/<ID son>.wem` (+ `.wav` déjà converti à côté), extraits par le bnk tool de LtMAO (non versionnés).
Noms : chaînes `Play_*`/`Stop_*` de `assets-source/briar/data/characters/briar/skins/skin0.py` (bloc `Briar_Base_SFX`, `events`). ID = hash **FNV-1 32 bits** du nom **en minuscules** (méthode : `docs/SFX_GUIDE.md`).

- **72 dossiers, 72 identifiés, aucun dossier sans correspondance.**
- Events sans dossier : tous les `Play_vo_*` (voix, banque VO non extraite), les `Stop_*` (pas de son, ils arrêtent un autre event) et `Play_sfx_Briar_BriarR_cast_heart`.
- Animation/frame : **pas trouvées**. Le `.bin` des animations (`animations/skin0.bin`) n'est pas dans `assets-source/` ; seul `skins/skin0.py` est présent. Par convention LoL : `OnCast` = début de l'attaque (élan), `OnHit` = impact sur la cible.
- Un même `.wem` peut apparaître sous plusieurs events/conteneurs (mêmes ID de son) : ce sont les mêmes fichiers, partagés.

## Auto-attaques normales (utilisées par le mod)

| Animation du mod | Event | Moment | Conteneurs (variantes) | Fichiers d'écoute (`assets-source/briar/sounds/review/`) |
|---|---|---|---|---|
| `Attack1_AB` | `Play_sfx_Briar_BriarBasicAttack_OnCast` (1625124708) | début | 304843090 (4) | `attack_cast_whoosh_var1-4` |
| `Attack1_AB` | `Play_sfx_Briar_BriarBasicAttack_OnHit` (1567502092) | impact | 119931192 (4), 295726846 (4), 659279845 (2), 670260552 (4), 751104609 (4) | `attack_hit_layerA..E_var*` |
| `Attack2_AB` | `..._BriarBasicAttack2_OnCast` / `_OnHit` | début / impact | mêmes fichiers que BasicAttack | idem |
| `Crit_A` + `Crit_B` | `..._BriarCritAttack_OnCast` (2945887220) / `_OnHit` (2145643548) | début / impact | mêmes fichiers (autres ID de conteneur) | idem |
| (non utilisé) `Attack3_AB` | `..._BriarBasicAttack3/4/5_OnCast` / `_OnHit` | début / impact | cast 336570738 (4) ; hit = A, B, D, E + 314544396 (4) au lieu de C | `attack345_*` |

## W Blood Frenzy (utilisés par le mod)

Bond : avec le VFX de lancement `Briar_Base_W_Frenzy_Activate` (envoyé par l'hôte à tous, `BriarSfx.FxSounds`), seul son si aucune cible n'est à portée après le bond. Début et fin de la frénésie : changement d'état du W vu par `BriarW.ClientTick` sur chaque machine (`BriarSfx.OnFrenzyChange`).

| Groupe | Event | Moment |
|---|---|---|
| `w_cast_jump` | `Play_sfx_Briar_BriarW_cast_foley_jump` (2077188739) | lancement (petit bond) |
| `w_cast` | `Play_sfx_Briar_BriarW_OnCast` (1578586691) | début de la frénésie |
| `w_frenzy_chains` | `Play_sfx_Briar_BriarWFrenzyBuff_OnBuffCast` (2678697167) | début de la frénésie (chaînes qui se brisent) |
| `w_frenzy_end` | `Play_sfx_Briar_BriarWFrenzyStateBuff_OnBuffDeactivate` (902903921) | fin de la frénésie |

## Q Head Rush (utilisés par le mod)

Pas d'événement son dans l'animation (`animations/skin0.py`) : dans LoL, `OnCast` part du script du sort et `hit_vfx` est le son de l'effet `Briar_Base_Q_Tar`.

| Groupe | Event | Moment | Branchement |
|---|---|---|---|
| `q_cast` | `Play_sfx_Briar_BriarQ_OnCast` (203196549) | début du bond (clip `Spell1_MidExit`) | `BriarSfx.OnAbilityClip`, chaque machine |
| `q_impact` | `Play_sfx_Briar_BriarQ_hit_vfx` (2926153695) | impact | avec `Briar_Base_Q_Chest_Tar` (`BriarSfx.FxSounds`), envoyé par l'hôte |

## E Chilling Scream (utilisés par le mod, 2026-12-14, à tester en jeu)

Dans `animations/skin0.py`, seul `Play_sfx_Briar_BriarEMis_missilecast` est un événement d'animation (clip `spell3_scream`, image 0). Les autres viennent du script du sort (`OnCast`, cri `small`/`large`, `OnHit`) ou d'un effet (`soundPersistentDefault` : `EMisStrong_cast_charge` = `Briar_Base_E_Charge_Up`, `EMis_missilelaunch` = `E_mis`, `EMisStrong_missilelaunch_charged` = `E_Mis_Max`, `EKnockback_buffcast` = `E_Mis_Collision_Tar`). Tout est joué avec les effets envoyés par l'hôte (`BriarSfx.FxSounds`), donc entendu par tous.
`_self` / `_other` : version « joueur » (stéréo) pour votre propre Briar, version « autres » sinon (`BriarSfx.OnFx`, suffixe `_*`).

| Groupe | Event | Moment | Variantes |
|---|---|---|---|
| `e_cast` | `Play_sfx_Briar_BriarE_OnCast` (439754593) | début de la charge | 1 (3,56 s) |
| `e_charge` | `Play_sfx_Briar_BriarEMisStrong_cast_charge` (1091939249) | début de la charge (son de `E_Charge_Up`) | 2 |
| `e_scream` | `Play_sfx_Briar_BriarEMis_missilecast` (375044477) | départ du cri | 1 |
| `e_scream_small_self` / `_other` | `..._BriarEMis_missilecast_small_self` (2990329022) / `_other` (1746877574) | départ du cri, charge partielle | 1 / 1 |
| `e_scream_large_self` / `_other` | `..._BriarEMis_missilecast_large_self` (3195834998) / `_other` (1582340286) | départ du cri, pleine charge | 3 / 3 |
| `e_launch` / `e_launch_max` | `..._BriarEMis_missilelaunch` (3811360857) / `..._BriarEMisStrong_missilelaunch_charged` (1505478577) | projectile (`E_mis` / `E_Mis_Max`) | 1 / 1 |
| `e_hit` / `e_hit_max` | `..._BriarEMis_OnHit` (4198118010) / `..._BriarEMisStrong_OnHit` (1269301111) | chaque ennemi touché | 1 / 1 |
| `e_wall` | `..._BriarEKnockback_buffcast` (575698162) | ennemi projeté contre un mur | 1 |

Non utilisés : `Stop_sfx_Briar_BriarEMis_missilelaunch` / `Stop_..._missilelaunch_charged` (pas de son ; le son du projectile se termine seul).

## Table complète

| Event | ID | Fichiers (`conteneur/son (durée)`) |
|---|---|---|
| `Play_sfx_Briar_BriarBasicAttack_OnCast` | 1625124708 | 304843090/275742538 (0.28s)<br>304843090/320610712 (0.34s)<br>304843090/337039456 (0.26s)<br>304843090/414523161 (0.27s) |
| `Play_sfx_Briar_BriarBasicAttack_OnHit` | 1567502092 | 119931192/191597392 (0.85s)<br>119931192/32396486 (1s)<br>119931192/64164795 (0.7s)<br>119931192/70560781 (0.91s)<br>295726846/111942398 (1s)<br>295726846/284225614 (0.97s)<br>295726846/390452907 (0.95s)<br>295726846/43677989 (0.98s)<br>659279845/346967776 (0.38s)<br>659279845/977937509 (0.24s)<br>670260552/130160735 (0.66s)<br>670260552/310498734 (0.52s)<br>670260552/408675584 (0.65s)<br>670260552/76517695 (0.62s)<br>751104609/181046112 (0.68s)<br>751104609/231841782 (0.74s)<br>751104609/309960044 (0.94s)<br>751104609/34203792 (0.77s) |
| `Play_sfx_Briar_BriarBasicAttack2_OnCast` | 3994717820 | 304843090/275742538 (0.28s)<br>304843090/320610712 (0.34s)<br>304843090/337039456 (0.26s)<br>304843090/414523161 (0.27s) |
| `Play_sfx_Briar_BriarBasicAttack2_OnHit` | 1688394068 | 119931192/191597392 (0.85s)<br>119931192/32396486 (1s)<br>119931192/64164795 (0.7s)<br>119931192/70560781 (0.91s)<br>295726846/111942398 (1s)<br>295726846/284225614 (0.97s)<br>295726846/390452907 (0.95s)<br>295726846/43677989 (0.98s)<br>659279845/346967776 (0.38s)<br>659279845/977937509 (0.24s)<br>670260552/130160735 (0.66s)<br>670260552/310498734 (0.52s)<br>670260552/408675584 (0.65s)<br>670260552/76517695 (0.62s)<br>751104609/181046112 (0.68s)<br>751104609/231841782 (0.74s)<br>751104609/309960044 (0.94s)<br>751104609/34203792 (0.77s) |
| `Play_sfx_Briar_BriarBasicAttack3_OnCast` | 2277430847 | 336570738/1010813170 (0.95s)<br>336570738/606436880 (1s)<br>336570738/82656728 (1.08s)<br>336570738/856453498 (0.96s) |
| `Play_sfx_Briar_BriarBasicAttack3_OnHit` | 3460479149 | 119931192/191597392 (0.85s)<br>119931192/32396486 (1s)<br>119931192/64164795 (0.7s)<br>119931192/70560781 (0.91s)<br>295726846/111942398 (1s)<br>295726846/284225614 (0.97s)<br>295726846/390452907 (0.95s)<br>295726846/43677989 (0.98s)<br>314544396/168061573 (0.84s)<br>314544396/664570177 (0.87s)<br>314544396/721212223 (0.96s)<br>314544396/954423942 (0.89s)<br>670260552/130160735 (0.66s)<br>670260552/310498734 (0.52s)<br>670260552/408675584 (0.65s)<br>670260552/76517695 (0.62s)<br>751104609/181046112 (0.68s)<br>751104609/231841782 (0.74s)<br>751104609/309960044 (0.94s)<br>751104609/34203792 (0.77s) |
| `Play_sfx_Briar_BriarBasicAttack4_OnCast` | 1445255326 | 336570738/1010813170 (0.95s)<br>336570738/606436880 (1s)<br>336570738/82656728 (1.08s)<br>336570738/856453498 (0.96s) |
| `Play_sfx_Briar_BriarBasicAttack4_OnHit` | 2188353066 | 119931192/191597392 (0.85s)<br>119931192/32396486 (1s)<br>119931192/64164795 (0.7s)<br>119931192/70560781 (0.91s)<br>295726846/111942398 (1s)<br>295726846/284225614 (0.97s)<br>295726846/390452907 (0.95s)<br>295726846/43677989 (0.98s)<br>314544396/168061573 (0.84s)<br>314544396/664570177 (0.87s)<br>314544396/721212223 (0.96s)<br>314544396/954423942 (0.89s)<br>670260552/130160735 (0.66s)<br>670260552/310498734 (0.52s)<br>670260552/408675584 (0.65s)<br>670260552/76517695 (0.62s)<br>751104609/181046112 (0.68s)<br>751104609/231841782 (0.74s)<br>751104609/309960044 (0.94s)<br>751104609/34203792 (0.77s) |
| `Play_sfx_Briar_BriarBasicAttack5_OnCast` | 1140946105 | 336570738/1010813170 (0.95s)<br>336570738/606436880 (1s)<br>336570738/82656728 (1.08s)<br>336570738/856453498 (0.96s) |
| `Play_sfx_Briar_BriarBasicAttack5_OnHit` | 903836035 | 119931192/191597392 (0.85s)<br>119931192/32396486 (1s)<br>119931192/64164795 (0.7s)<br>119931192/70560781 (0.91s)<br>295726846/111942398 (1s)<br>295726846/284225614 (0.97s)<br>295726846/390452907 (0.95s)<br>295726846/43677989 (0.98s)<br>314544396/168061573 (0.84s)<br>314544396/664570177 (0.87s)<br>314544396/721212223 (0.96s)<br>314544396/954423942 (0.89s)<br>670260552/130160735 (0.66s)<br>670260552/310498734 (0.52s)<br>670260552/408675584 (0.65s)<br>670260552/76517695 (0.62s)<br>751104609/181046112 (0.68s)<br>751104609/231841782 (0.74s)<br>751104609/309960044 (0.94s)<br>751104609/34203792 (0.77s) |
| `Play_sfx_Briar_BriarBasicAttack6_OnCast` | 312586600 | 304843090/275742538 (0.28s)<br>304843090/320610712 (0.34s)<br>304843090/337039456 (0.26s)<br>304843090/414523161 (0.27s) |
| `Play_sfx_Briar_BriarBasicAttack6_OnHit` | 3424469880 | 119931192/191597392 (0.85s)<br>119931192/32396486 (1s)<br>119931192/64164795 (0.7s)<br>119931192/70560781 (0.91s)<br>295726846/111942398 (1s)<br>295726846/284225614 (0.97s)<br>295726846/390452907 (0.95s)<br>295726846/43677989 (0.98s)<br>659279845/346967776 (0.38s)<br>659279845/977937509 (0.24s)<br>670260552/130160735 (0.66s)<br>670260552/310498734 (0.52s)<br>670260552/408675584 (0.65s)<br>670260552/76517695 (0.62s)<br>751104609/181046112 (0.68s)<br>751104609/231841782 (0.74s)<br>751104609/309960044 (0.94s)<br>751104609/34203792 (0.77s) |
| `Play_sfx_Briar_BriarBasicAttackFrenzy_OnCast` | 2869900170 | 414317511/111684265 (1.37s)<br>414317511/549156362 (1.58s)<br>414317511/625915167 (1.79s)<br>414317511/637934841 (0.86s) |
| `Play_sfx_Briar_BriarBasicAttackFrenzy_OnHit` | 4041037182 | 355856382/19611527 (0.75s)<br>355856382/530919773 (0.73s)<br>355856382/932071851 (0.87s)<br>355856382/989498368 (1.08s) |
| `Play_sfx_Briar_BriarBasicAttackFrenzy2_OnCast` | 3299355034 | 414317511/111684265 (1.37s)<br>414317511/549156362 (1.58s)<br>414317511/625915167 (1.79s)<br>414317511/637934841 (0.86s) |
| `Play_sfx_Briar_BriarBasicAttackFrenzy2_OnHit` | 2685271502 | 355856382/19611527 (0.75s)<br>355856382/530919773 (0.73s)<br>355856382/932071851 (0.87s)<br>355856382/989498368 (1.08s) |
| `Play_sfx_Briar_BriarBasicAttackFrenzy3_OnCast` | 2700724837 | 414317511/111684265 (1.37s)<br>414317511/549156362 (1.58s)<br>414317511/625915167 (1.79s)<br>414317511/637934841 (0.86s) |
| `Play_sfx_Briar_BriarBasicAttackFrenzy3_OnHit` | 1884358887 | 355856382/19611527 (0.75s)<br>355856382/530919773 (0.73s)<br>355856382/932071851 (0.87s)<br>355856382/989498368 (1.08s) |
| `Play_sfx_Briar_BriarBasicAttackTower_OnCast` | 3644295663 | 1009740386/1010813170 (0.95s)<br>1009740386/606436880 (1s)<br>1009740386/82656728 (1.08s)<br>1009740386/856453498 (0.96s) |
| `Play_sfx_Briar_BriarBasicAttackTower_OnHit` | 1186421853 | 279764297/168061573 (0.84s)<br>279764297/664570177 (0.87s)<br>279764297/721212223 (0.96s)<br>279764297/954423942 (0.89s)<br>38668982/191597392 (0.85s)<br>38668982/32396486 (1s)<br>38668982/64164795 (0.7s)<br>38668982/70560781 (0.91s)<br>719775458/130160735 (0.66s)<br>719775458/310498734 (0.52s)<br>719775458/408675584 (0.65s)<br>719775458/76517695 (0.62s)<br>735680846/181046112 (0.68s)<br>735680846/231841782 (0.74s)<br>735680846/309960044 (0.94s)<br>735680846/34203792 (0.77s)<br>869227075/111942398 (1s)<br>869227075/284225614 (0.97s)<br>869227075/390452907 (0.95s)<br>869227075/43677989 (0.98s) |
| `Play_sfx_Briar_BriarCritAttack_OnCast` | 2945887220 | 723464669/275742538 (0.28s)<br>723464669/320610712 (0.34s)<br>723464669/337039456 (0.26s)<br>723464669/414523161 (0.27s) |
| `Play_sfx_Briar_BriarCritAttack_OnHit` | 2145643548 | 1002722288/130160735 (0.66s)<br>1002722288/310498734 (0.52s)<br>1002722288/408675584 (0.65s)<br>1002722288/76517695 (0.62s)<br>1061511700/181046112 (0.68s)<br>1061511700/231841782 (0.74s)<br>1061511700/309960044 (0.94s)<br>1061511700/34203792 (0.77s)<br>177227102/111942398 (1s)<br>177227102/284225614 (0.97s)<br>177227102/390452907 (0.95s)<br>177227102/43677989 (0.98s)<br>291360542/346967776 (0.38s)<br>291360542/977937509 (0.24s)<br>720284990/191597392 (0.85s)<br>720284990/32396486 (1s)<br>720284990/64164795 (0.7s)<br>720284990/70560781 (0.91s) |
| `Play_sfx_Briar_BriarCritAttackFrenzy_OnCast` | 2077068730 | 465771217/637934841 (0.86s) |
| `Play_sfx_Briar_BriarCritAttackFrenzy_OnHit` | 2931357294 | 1002722288/130160735 (0.66s)<br>1002722288/310498734 (0.52s)<br>1002722288/408675584 (0.65s)<br>1002722288/76517695 (0.62s)<br>1061511700/181046112 (0.68s)<br>1061511700/231841782 (0.74s)<br>1061511700/309960044 (0.94s)<br>1061511700/34203792 (0.77s)<br>177227102/111942398 (1s)<br>177227102/284225614 (0.97s)<br>177227102/390452907 (0.95s)<br>177227102/43677989 (0.98s)<br>694234969/19611527 (0.75s)<br>694234969/530919773 (0.73s)<br>694234969/932071851 (0.87s)<br>694234969/989498368 (1.08s)<br>720284990/191597392 (0.85s)<br>720284990/32396486 (1s)<br>720284990/64164795 (0.7s)<br>720284990/70560781 (0.91s) |
| `Play_sfx_Briar_BriarE_OnCast` | 439754593 | 336405897/939574918 (3.56s) |
| `Play_sfx_Briar_BriarEKnockback_buffcast` | 575698162 | 50151877/319889801 (1.76s) |
| `Play_sfx_Briar_BriarEMis_missilecast` | 375044477 | 261100005/736091677 (0.75s) |
| `Play_sfx_Briar_BriarEMis_missilecast_large_other` | 1582340286 | 501358459/133637003 (3.33s)<br>501358459/242189065 (2.82s)<br>501358459/879257785 (3.16s) |
| `Play_sfx_Briar_BriarEMis_missilecast_large_self` | 3195834998 | 746751556/37049188 (2.82s)<br>746751556/573088253 (3.16s)<br>746751556/984385668 (3.33s) |
| `Play_sfx_Briar_BriarEMis_missilecast_small_other` | 1746877574 | 49239444/769049981 (3.9s) |
| `Play_sfx_Briar_BriarEMis_missilecast_small_self` | 2990329022 | 343534020/484072403 (3.9s) |
| `Play_sfx_Briar_BriarEMis_missilelaunch` | 3811360857 | 265515041/507172420 (1.46s) |
| `Play_sfx_Briar_BriarEMis_OnHit` | 4198118010 | 716751658/506927118 (1.96s) |
| `Play_sfx_Briar_BriarEMisStrong_cast_charge` | 1091939249 | 359029221/733756885 (2.04s)<br>359029221/751954609 (1.72s) |
| `Play_sfx_Briar_BriarEMisStrong_missilelaunch_charged` | 1505478577 | 967348273/397557461 (1.76s) |
| `Play_sfx_Briar_BriarEMisStrong_OnHit` | 1269301111 | 974389731/980012549 (1.79s) |
| `Play_sfx_Briar_BriarQ_hit_vfx` | 2926153695 | 55171993/463314778 (2.85s) |
| `Play_sfx_Briar_BriarQ_OnCast` | 203196549 | 202083169/438296832 (1.02s) |
| `Play_sfx_Briar_BriarR_buffactive_rampup` | 3901457737 | 987423007/804762565 (2.39s) |
| `Play_sfx_Briar_BriarR_buffdeactive` | 4072401226 | 780825254/662968307 (0.65s) |
| `Play_sfx_Briar_BriarR_cast_warning` | 1713250282 | 144720979/484361502 (4.8s)<br>754391674/701791218 (3.27s) |
| `Play_sfx_Briar_BriarR_hit_other` | 1290359258 | 507560762/253409860 (3.55s) |
| `Play_sfx_Briar_BriarR_hit_self` | 1498890666 | 82578957/779620718 (3.55s) |
| `Play_sfx_Briar_BriarR_OnCast` | 1265575348 | 771101463/342737364 (1.4s) |
| `Play_sfx_Briar_BriarR_OnHit` | 460152284 | 486288946/699304794 (2.34s) |
| `Play_sfx_Briar_BriarR_OnMissileCast` | 3968568794 | 125619044/1021663647 (1.82s) |
| `Play_sfx_Briar_BriarR_OnMissileLaunch` | 2973410914 | 382208463/743637258 (2.06s) |
| `Play_sfx_Briar_BriarRSelf_cast2` | 509194689 | 419938828/11023479 (1.22s)<br>940605887/712002047 (1.5s) |
| `Play_sfx_Briar_BriarRSelf_oml2` | 3358469650 | 765232711/400504619 (2.02s) |
| `Play_sfx_Briar_BriarRVictim_OnBuffActivate` | 3958462685 | 87752185/909947395 (3.81s) |
| `Play_sfx_Briar_BriarW_buffdeactivate_bloodlust` | 2188445713 | 7939705/588336155 (2.04s) |
| `Play_sfx_Briar_BriarW_cast_foley_jump` | 2077188739 | 502616432/278118987 (0.51s) |
| `Play_sfx_Briar_BriarW_cast_foley_run` | 3087182170 | 204324084/104094461 (0.27s)<br>204324084/249823804 (0.17s)<br>204324084/336855958 (0.24s)<br>204324084/36546202 (0.3s) |
| `Play_sfx_Briar_BriarW_OnCast` | 1578586691 | 931275663/1068437254 (1.99s) |
| `Play_sfx_Briar_BriarWAttackSpell_buffactivate_others` | 352621071 | 935554259/371292724 (3.02s) |
| `Play_sfx_Briar_BriarWAttackSpell_buffactivate_self` | 3856742472 | 344157839/509331730 (3.02s) |
| `Play_sfx_Briar_BriarWFrenzyBuff_OnBuffCast` | 2678697167 | 174014476/695965516 (1.91s) |
| `Play_sfx_Briar_BriarWFrenzyStateBuff_OnBuffActivate` | 4083082816 | 692617755/746882258 (5.61s) |
| `Play_sfx_Briar_BriarWFrenzyStateBuff_OnBuffDeactivate` | 902903921 | 253498600/91671801 (1.78s) |
| `Play_sfx_Briar_Dance3D_buffactivate_foot` | 3343034977 | 670106962/1029052334 (0.36s)<br>670106962/1057816647 (0.42s)<br>670106962/12647607 (0.47s)<br>670106962/140790641 (0.37s)<br>670106962/14388814 (0.46s)<br>670106962/327512312 (0.53s)<br>670106962/526357828 (0.36s)<br>670106962/550342467 (0.51s)<br>670106962/590304255 (0.34s)<br>670106962/673565142 (0.43s)<br>670106962/937087942 (0.46s)<br>670106962/991283023 (0.39s) |
| `Play_sfx_Briar_Death3D_cast` | 1148458886 | 441395493/807751399 (5.14s) |
| `Play_sfx_Briar_Homeguard3D_buffactivate` | 1493551965 | 565714545/104094461 (0.27s)<br>565714545/249823804 (0.17s)<br>565714545/336855958 (0.24s)<br>565714545/36546202 (0.3s) |
| `Play_sfx_Briar_Homeguard3D_in_buffactivate` | 3127063887 | 741837993/387451397 (1.54s) |
| `Play_sfx_Briar_Idle3D_var1_buffactivate` | 4265227420 | 386804026/185210668 (2.58s) |
| `Play_sfx_Briar_Idle3D_var2_buffactivate` | 3876159681 | 151223055/1031142931 (5.01s) |
| `Play_sfx_Briar_Joke3D_buffactivate` | 1364497640 | 1042883872/395517624 (7.4s) |
| `Play_sfx_Briar_Laugh3D_buffactivate` | 1470708156 | 526095263/1066828375 (2.43s) |
| `Play_sfx_Briar_Laugh3D_buffactivate_foot` | 1347195111 | 666246023/106608387 (0.27s)<br>666246023/114262673 (0.4s)<br>666246023/52706850 (0.44s)<br>666246023/829747541 (0.35s)<br>666246023/96573516 (0.41s)<br>666246023/975454622 (0.42s) |
| `Play_sfx_Briar_Recall3D_leadin` | 1136188969 | 792055006/386452778 (8.86s) |
| `Play_sfx_Briar_Recall3D_winddown` | 3253688096 | 905076622/804271558 (2.1s) |
| `Play_sfx_Briar_Respawn3D_buffactivate` | 3622343873 | 156635828/804271558 (2.1s) |
| `Play_sfx_Briar_Taunt3D_buffactivate` | 3453156257 | 872240225/796974254 (3.88s) |

## R Certain Death (utilisés par le mod, 2026-12-14)

Moments : clips de l'animation du R (`BriarRFx.OnAbilityClipSound`, chaque machine) ou effets envoyés par l'hôte (`BriarSfx.FxSounds`). Tous les fichiers vérifiés (présents, non vides, durées = table ci-dessus).

| Groupe | Event | Moment |
|---|---|---|
| `r_cast` | `Play_sfx_Briar_BriarR_OnCast` | début du temps de lancement (clip `spell4_cast_in`) |
| `r_missile_cast`, `r_missile_launch` | `..._BriarR_OnMissileCast`, `..._OnMissileLaunch` | coup de pied (clip `Spell4_Cast_torun0`) |
| `r_warning_a`, `r_warning_b` | `..._BriarR_cast_warning` (2 conteneurs = 2 couches) | coup de pied (LoL : avertissement global après le temps de lancement) |
| `r_hit_other` + `r_victim` | `..._BriarR_hit_other`, `..._BriarRVictim_OnBuffActivate` | le projectile touche la proie (avec `R_Mis_Tar`) ; `r_hit_self` est dans le bundle mais pas utilisé (version entendue par la victime dans LoL) |
| `r_cast2_a`, `r_cast2_b` | `..._BriarRSelf_cast2` (2 couches) | transformation (clip `Spell4_Transform`) |
| `r_oml2` | `..._BriarRSelf_oml2` | départ du bond (clip `spell4_dash_enter`) |
| `r_onhit` | `..._BriarR_OnHit` | explosion à l'arrivée (avec `R_tar`) |
| `r_buff_rampup` (+ `w_frenzy_chains`) | `..._BriarR_buffactive_rampup` | début de l'Hématomanie (`BriarW.ClientTick` → `BriarSfx.OnFrenzyChange(isR)`) |
| `r_buff_end` (+ `w_frenzy_end`) | `..._BriarR_buffdeactive` | fin de l'Hématomanie |
