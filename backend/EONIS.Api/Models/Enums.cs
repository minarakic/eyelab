namespace EONIS.Api.Models;

//Uloga korisnika u sistemu
public enum Uloga
{
    ADMIN,
    CUSTOMER
}

//Status porudžbine kroz njen životni ciklus
public enum StatusPorudzbine
{
    KREIRANA,
    PLACENA,
    POSLATA,
    ISPORUCENA,
    OTKAZANA
}

//Status transakcije - plaćanja preko Stripe
public enum StatusTransakcije
{
    NA_CEKANJU,
    USPESNA,
    NEUSPESNA
}
