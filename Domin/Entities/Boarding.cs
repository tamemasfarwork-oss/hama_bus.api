using System;
using System.Collections.Generic;

namespace Domin.Entities;

public partial class Boarding
{
    public int BoardingId { get; set; } // رقم سجل الصعود (المفتاح الأساسي)

    public int CitizenId { get; set; } // رقم المواطن الذي صعد

    public int TripId { get; set; } // رقم الرحلة التي صعد عليها

    public int StopId { get; set; } // رقم المحطة التي صعد منها

    public DateTime ScanTime { get; set; } // وقت مسح الـ QR (بتوقيت UTC)

    public string PassengerTypeAtBoarding { get; set; } = null!; // نوع الراكب لحظة الصعود (يبقى صحيحاً حتى لو تغيّر نوعه لاحقاً)

    public int? DestinationStopId { get; set; } // رقم المحطة التي سينزل فيها (اختيارية، قد لا يحددها الراكب)

    public virtual Citizen Citizen { get; set; } = null!; // المواطن الذي صعد

    public virtual Stop? DestinationStop { get; set; } // محطة النزول (اختيارية)

    public virtual Stop Stop { get; set; } = null!; // محطة الصعود

    public virtual Trip Trip { get; set; } = null!; // الرحلة التي تم الصعود عليها
}
