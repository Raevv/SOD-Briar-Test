# Briar R : Certain Death (données LoL)

Source : wiki officiel LoL, page Briar, texte relevé le 2026-12-14 (« Last changed V26.24 »). Résumé (pas une copie), chiffres exacts.

## Valeurs
| Donnée | LoL | Converti SoD (1 unité LoL = 0,01 m) |
|---|---|---|
| Coût | 5 % des PV actuels | idem |
| Recharge | 120 / 100 / 80 s | idem (niveau du sort) |
| Temps de lancement | 1 s (coup de pied) • 1,25 s (avant le bond, si touché) | idem |
| Portée du projectile | 12 000 | 120 m |
| Largeur | 320 | 3,2 m |
| Vitesse du projectile | 2 000 | 20 m/s |
| Vitesse du bond | 2 500 → 5 000 (accélère) | 25 → 50 m/s |
| Rayon de l'explosion à l'arrivée | 575 (bord) | 5,75 m |
| Dégâts magiques à l'arrivée | 150 / 250 / 350 (+130 % AP) | idem, AP = puissance |
| Peur (ennemis non marqués) | 1,5 s, ralentis de 35 % | idem |
| Hématomanie : vol de vie | 10 / 15 / 20 % | idem |
| Hématomanie : vitesse de déplacement en plus | 10 / 20 / 30 % | idem |
| Hématomanie : armure et résistance magique bonus | 20 % de l'AD | SoD n'a que l'armure : 20 % de l'attaque en armure |
| Atterrissage | 100 unités devant la cible | 1 m |

## Mécaniques
- Projectile dans la direction visée, marque le **premier champion** touché (proie), révélée, canalisations interrompues.
- Touché : Briar se purge des contrôles, insensible aux contrôles pendant le 2e temps de lancement, puis bondit vers la cible (la suit, sans distance max), insensible aux déplacements pendant le bond. Bondit même si la cible meurt avant.
- Arrivée : explosion autour de la cible (dégâts à la cible et aux ennemis proches), peur des ennemis non marqués 1,5 s (ralentis 35 %), puis **Hématomanie**.
- Hématomanie : tous les effets de Blood Frenzy (W) + bonus ci-dessus ; priorité absolue à la cible marquée, sans limite de portée ; si elle n'est pas attaquable, ciblage normal. Dure jusqu'à la disparition de la marque (mort de Briar ou de la cible incluse).
- Lancer Chilling Scream (E) retire la marque et met fin à l'Hématomanie. Head Rush (Q) ne change pas la priorité de ciblage.
- Blood Frenzy pendant l'Hématomanie : aucun bonus en plus, ne la remplace pas, mais permet Snack Attack ; tout s'arrête à la fin de l'Hématomanie. Entrer en Hématomanie pendant Blood Frenzy remplace la frénésie du W.
- Pendant l'Hématomanie, le R est désactivé ; les déplacements et attaques sont incontrôlables.
- Projectile qui ne touche rien : effet d'expiration (`Briar_R_Mis_Expire`), pas de bond, recharge normale.
