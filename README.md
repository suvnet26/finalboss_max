Rasmus projekt:
Två saker som är bra gjorda:
Kärnlogik för validering av personnummer,
bra inkapsling. 
Bank account (create), snyggt sätt att välja konstruktor     beroende på typid / typ av bankkonto. 
bra null hantering i sql och även i c# koden

två förslag på förbättringar:
transaction på update bankaccoount
interface på useraccounts.

en fråga om något hen inte förstod:
luhnsum 
namngivning på GetBankAccountBy id, skulle accountid vara ”auto increment id pk” eller ”konto-    nummer + clearing etc” 

mitt projekt:
Två saker som är bra gjorda
Snyggt gjort med samma login-meny oavsett admin/user, utan att behöva upprepa samma kod, skickar bara med olika authorizations baserat på vilken "app" man använder.
Bra gjort med interfaces som blir tydliga och gör det dem skall. Bra jobbat med SRP

Två förslag på förbättringar
Flytta ut metoder från Ui-lagret, snygga till det så det blir mer lättläst med switch-satserna, blir svårt att hitta när man inte är insatt.
Ytterligare validering, om ex. data skulle vara felaktig från databasen.

En fråga om något hen inte förstod
Tuples, hur det skickas fram och tillbaka blev rörigt för mig som inte jobbat med det tidigare.
