using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dtos
{
    public record SifarniciZaFakturuDto(
        List<SifarnikDto> Drzave,
        List<SifarnikDto> Opstine,
        List<SifarnikDto> Valute,
        List<SifarnikDto> NaciniPlacanja,
        List<SifarnikDto> VrsteDokumenta,
        List<SifarnikDto> Magacini,
        List<SifarnikDto> JediniceMere,
        List<SifarnikDto> PoreskeStope);        
}
