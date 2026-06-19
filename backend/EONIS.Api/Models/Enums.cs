namespace EONIS.Api.Models;

/// <summary>Uloga korisnika u sistemu (RBAC).</summary>
public enum Uloga
{
    ADMIN,
    CUSTOMER
}

/// <summary>Status porudžbine kroz njen životni ciklus.</summary>
public enum StatusPorudzbine
{
    KREIRANA,
    PLACENA,
    POSLATA,
    ISPORUCENA,
    OTKAZANA
}

/// <summary>Status transakcije (plaćanja preko Stripe-a).</summary>
public enum StatusTransakcije
{
    NA_CEKANJU,
    USPESNA,
    NEUSPESNA
}
