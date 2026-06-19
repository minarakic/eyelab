# Stripe – uputstvo za podešavanje (test mode)

Plaćanje u EONIS-u koristi **Stripe Checkout** (Stripe-ova hostovana stranica za karticu) i
**webhook** koji detektuje uspešnu uplatu, umanjuje lager, označava porudžbinu kao `PLACENA`
i beleži transakciju vidljivu administratoru.

Da bi plaćanje radilo, potrebno je da napraviš **besplatan Stripe nalog** i uneseš ključeve.

---

## ⚡ Trenutno stanje (već podešeno)

- **Secret key** i **Webhook secret** su već uneti u
  `backend/EONIS.Api/appsettings.Development.json` (taj fajl je u `.gitignore` – ne ide u repo).
- **Stripe CLI** je već preuzet u `.tools/stripe.exe`.
- Da pokreneš webhook lokalno, dovoljna je jedna komanda (PowerShell, iz korena projekta):

  ```powershell
  .\.tools\stripe.exe listen --forward-to http://localhost:5036/api/placanje/webhook
  ```

  > Prvi put će tražiti `stripe login` (otvara pregledač i potvrdiš). Alternativno, dodaj
  > `--api-key sk_test_...` da preskočiš login.

- Test kartica: `4242 4242 4242 4242`, datum u budućnosti, bilo koji CVC.

Ostatak ovog dokumenta objašnjava ceo proces (za referencu / dokumentaciju).

---

## 1. Napravi Stripe nalog i pronađi ključeve

1. Registruj se na [https://dashboard.stripe.com/register](https://dashboard.stripe.com/register).
2. Ostani u **Test mode** (prekidač gore desno – „Test mode").
3. Idi na **Developers → API keys**. Tu su:
   - **Secret key** (`sk_test_...`)
   - **Publishable key** (`pk_test_...`)

## 2. Unesi ključeve u backend

U `backend/EONIS.Api/appsettings.json`, sekcija `Stripe`:

```json
"Stripe": {
  "SecretKey": "sk_test_...",
  "PublishableKey": "pk_test_...",
  "WebhookSecret": "whsec_...",
  "Currency": "rsd",
  "SuccessUrl": "http://localhost:4200/placanje/uspeh",
  "CancelUrl": "http://localhost:4200/placanje/otkazano"
}
```

> **Napomena o valuti:** Stripe test nalozi (zavisno od zemlje naloga) ne podržavaju uvek `rsd`.
> Ako prilikom plaćanja dobiješ grešku o valuti, promeni `"Currency"` u `"eur"` ili `"usd"`.

## 3. Pokreni webhook lokalno (Stripe CLI)

Webhook je poziv koji Stripe šalje tvom backend-u kad se uplata završi. Da bi stizao na
`localhost`, koristi **Stripe CLI**:

1. Instaliraj Stripe CLI: [https://stripe.com/docs/stripe-cli](https://stripe.com/docs/stripe-cli)
   (na Windows-u: `scoop install stripe` ili preuzmi `.exe`).
2. Prijavi se: `stripe login`
3. Pokreni preslušavanje i prosleđivanje na backend:

   ```bash
   stripe listen --forward-to http://localhost:5036/api/placanje/webhook
   ```

4. CLI će ispisati **webhook signing secret** (`whsec_...`) – kopiraj ga u
   `appsettings.json` → `Stripe:WebhookSecret`.

Ostavi `stripe listen` da radi u zasebnom terminalu dok testiraš plaćanje.

## 4. Testiraj plaćanje

1. Pokreni backend (`dotnet run`) i frontend (`ng serve`), kao i `stripe listen`.
2. Prijavi se kao kupac, dodaj proizvod u korpu, idi na **Plaćanje**, unesi adresu, klikni
   **Plati karticom**.
3. Na Stripe stranici unesi **test karticu**:
   - Broj: `4242 4242 4242 4242`
   - Datum: bilo koji u budućnosti (npr. `12/34`)
   - CVC: bilo koja 3 cifre (npr. `123`)
4. Nakon uspešne uplate:
   - bićeš vraćena na stranicu **uspeh**,
   - Stripe šalje webhook → backend umanjuje lager, porudžbina postaje `PLACENA`,
   - transakcija je vidljiva administratoru (Admin panel → Transakcije).

## Tok (ukratko)

```
Korpa → Plaćanje (adresa) → POST /api/placanje/checkout
   → kreira porudžbinu (KREIRANA) + Stripe Checkout sesiju → redirect na Stripe
   → kupac plaća test karticom
   → Stripe šalje webhook (checkout.session.completed) na /api/placanje/webhook
   → backend: umanji lager, status = PLACENA, kreiraj Transakciju (USPESNA, webhookVerifikovan)
   → Admin vidi transakciju (proizvod, cena, količina, kupac)
```
