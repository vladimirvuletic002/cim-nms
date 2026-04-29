namespace FTN.ESI.SIMES.CIM.CIMAdapter.Importer
{
	using FTN.Common;

	/// <summary>
	/// PowerTransformerConverter has methods for populating
	/// ResourceDescription objects using PowerTransformerCIMProfile_Labs objects.
	/// </summary>
	public static class PowerTransformerConverter
	{

		#region Populate ResourceDescription
		public static void PopulateIdentifiedObjectProperties(FTN.IdentifiedObject cimIdentifiedObject, ResourceDescription rd)
		{
			if ((cimIdentifiedObject != null) && (rd != null))
			{
				if (cimIdentifiedObject.MRIDHasValue)
				{
					rd.AddProperty(new Property(ModelCode.IDOBJ_MRID, cimIdentifiedObject.MRID));
				}
				if (cimIdentifiedObject.NameHasValue)
				{
					rd.AddProperty(new Property(ModelCode.IDOBJ_NAME, cimIdentifiedObject.Name));
				}
                if (cimIdentifiedObject.AliasNameHasValue)
                {
                    rd.AddProperty(new Property(ModelCode.IDOBJ_ALIASNAME, cimIdentifiedObject.AliasName));
                }
            }
		}


		public static void PopulatePowerSystemResourceProperties(FTN.PowerSystemResource cimPowerSystemResource, ResourceDescription rd)
		{
			if ((cimPowerSystemResource != null) && (rd != null))
			{
				PowerTransformerConverter.PopulateIdentifiedObjectProperties(cimPowerSystemResource, rd);
			}
		}


		public static void PopulateEquipmentProperties(FTN.Equipment cimEquipment, ResourceDescription rd)
		{
			if ((cimEquipment != null) && (rd != null))
			{
				PowerTransformerConverter.PopulatePowerSystemResourceProperties(cimEquipment, rd);

				if (cimEquipment.AggregateHasValue)
				{
					rd.AddProperty(new Property(ModelCode.EQUIPMENT_AGGREGATE, cimEquipment.Aggregate));
				}
				if (cimEquipment.NormallyInServiceHasValue)
				{
					rd.AddProperty(new Property(ModelCode.EQUIPMENT_NORMALLYINSERVICE, cimEquipment.NormallyInService));
				}
			}
		}

		public static void PopulateConductingEquipmentProperties(FTN.ConductingEquipment cimConductingEquipment, ResourceDescription rd)
		{
			if ((cimConductingEquipment != null) && (rd != null))
			{
				PowerTransformerConverter.PopulateEquipmentProperties(cimConductingEquipment, rd);
			}
		}

        public static void PopulateBasicIntervalScheduleProperties(FTN.BasicIntervalSchedule cimBasicIntervalSchedule, ResourceDescription rd)
        {
            if ((cimBasicIntervalSchedule != null) && (rd != null))
            {
                // Najpre popuni nasleđena polja iz IdentifiedObject
                PowerTransformerConverter.PopulateIdentifiedObjectProperties(cimBasicIntervalSchedule, rd);

                if (cimBasicIntervalSchedule.StartTimeHasValue)
                {
                    rd.AddProperty(new Property(ModelCode.BASICINTERVALSCHEDULE_STARTTIME, cimBasicIntervalSchedule.StartTime));
                }
                if (cimBasicIntervalSchedule.Value1MultiplierHasValue)
                {
                    rd.AddProperty(new Property(ModelCode.BASICINTERVALSCHEDULE_VALUE1MULTIPLIER, (short)GetDMSUnitMultiplier(cimBasicIntervalSchedule.Value1Multiplier)));
                }
                if (cimBasicIntervalSchedule.Value1UnitHasValue)
                {
                    rd.AddProperty(new Property(ModelCode.BASICINTERVALSCHEDULE_VALUE1UNIT, (short)GetDMSUnitSymbol(cimBasicIntervalSchedule.Value1Unit)));
                }
                if (cimBasicIntervalSchedule.Value2MultiplierHasValue)
                {
                    rd.AddProperty(new Property(ModelCode.BASICINTERVALSCHEDULE_VALUE2MULTIPLIER, (short)GetDMSUnitMultiplier(cimBasicIntervalSchedule.Value2Multiplier)));
                }
                if (cimBasicIntervalSchedule.Value2UnitHasValue)
                {
                    rd.AddProperty(new Property(ModelCode.BASICINTERVALSCHEDULE_VALUE2UNIT, (short)GetDMSUnitSymbol(cimBasicIntervalSchedule.Value2Unit)));
                }
            }
        }

        public static void PopulateRegularIntervalScheduleProperties(FTN.RegularIntervalSchedule cimRegularIntervalSchedule, ResourceDescription rd)
        {
            if ((cimRegularIntervalSchedule != null) && (rd != null))
            {
                PowerTransformerConverter.PopulateBasicIntervalScheduleProperties(cimRegularIntervalSchedule, rd);
            }
        }

        public static void PopulateRegularTimePointProperties(FTN.RegularTimePoint cimRegularTimePoint, ResourceDescription rd, ImportHelper importHelper, TransformAndLoadReport report)
        {
            if ((cimRegularTimePoint != null) && (rd != null))
            {
                // Najpre popuni nasleđena polja iz IdentifiedObject
                PowerTransformerConverter.PopulateIdentifiedObjectProperties(cimRegularTimePoint, rd);

                // sequenceNumber
                if (cimRegularTimePoint.SequenceNumberHasValue)
                {
                    rd.AddProperty(new Property(ModelCode.REGULARTIMEPOINT_SEQUENCENUMBER, cimRegularTimePoint.SequenceNumber));
                }

                // value1
                if (cimRegularTimePoint.Value1HasValue)
                {
                    rd.AddProperty(new Property(ModelCode.REGULARTIMEPOINT_VALUE1, cimRegularTimePoint.Value1));
                }

                // value2
                if (cimRegularTimePoint.Value2HasValue)
                {
                    rd.AddProperty(new Property(ModelCode.REGULARTIMEPOINT_VALUE2, cimRegularTimePoint.Value2));
                }

                // referenca na RegularIntervalSchedule
                if (cimRegularTimePoint.IntervalScheduleHasValue)
                {
                    long gid = importHelper.GetMappedGID(cimRegularTimePoint.IntervalSchedule.ID);
                    if (gid < 0)
                    {
                        report.Report.Append("WARNING: Convert ").Append(cimRegularTimePoint.GetType().ToString()).Append(" rdfID = \"").Append(cimRegularTimePoint.ID);
                        report.Report.Append("\" - Failed to set reference to IntervalSchedule: rdfID \"").Append(cimRegularTimePoint.IntervalSchedule.ID).AppendLine(" \" is not mapped to GID!");
                    }
                    rd.AddProperty(new Property(ModelCode.REGULARTIMEPOINT_REGULARINTERVALSCHEDULE, gid));
                }
            }
        }

        public static void PopulateRegulatingControlProperties(FTN.RegulatingControl cimRegulatingControl, ResourceDescription rd)
        {
            if ((cimRegulatingControl != null) && (rd != null))
            {
                // Popuni polja nasleđena iz IdentifiedObject i PowerSystemResource
                PowerTransformerConverter.PopulatePowerSystemResourceProperties(cimRegulatingControl, rd);

                // Discrete
                if (cimRegulatingControl.DiscreteHasValue)
                {
                    rd.AddProperty(new Property(ModelCode.REGULATINGCONTROL_DISCRETE, cimRegulatingControl.Discrete));
                }

                // Mode (enum)
                if (cimRegulatingControl.ModeHasValue)
                {
                    rd.AddProperty(new Property(ModelCode.REGULATINGCONTROL_MODE, (short)cimRegulatingControl.Mode));
                }

                // MonitoredPhase (enum)
                if (cimRegulatingControl.MonitoredPhaseHasValue)
                {
                    rd.AddProperty(new Property(ModelCode.REGULATINGCONTROL_MONITOREDPHASE, (short)cimRegulatingControl.MonitoredPhase));
                }

                // TargetRange
                if (cimRegulatingControl.TargetRangeHasValue)
                {
                    rd.AddProperty(new Property(ModelCode.REGULATINGCONTROL_TARGETRANGE, cimRegulatingControl.TargetRange));
                }

                // TargetValue
                if (cimRegulatingControl.TargetValueHasValue)
                {
                    rd.AddProperty(new Property(ModelCode.REGULATINGCONTROL_TARGETVALUE, cimRegulatingControl.TargetValue));
                }
            }
        }

        public static void PopulateSeasonDayTypeScheduleProperties(FTN.SeasonDayTypeSchedule cimSchedule, ResourceDescription rd, ImportHelper importHelper, TransformAndLoadReport report)
        {
            if ((cimSchedule != null) && (rd != null))
            {
                // Popuni nasleđena polja iz RegularIntervalSchedule -> BasicIntervalSchedule -> IdentifiedObject
                PowerTransformerConverter.PopulateRegularIntervalScheduleProperties(cimSchedule, rd);

                // DayType referenca
                if (cimSchedule.DayTypeHasValue)
                {
                    long gid = importHelper.GetMappedGID(cimSchedule.DayType.ID);
                    if (gid < 0)
                    {
                        report.Report.Append("WARNING: Convert ").Append(cimSchedule.GetType().ToString()).Append(" rdfID = \"").Append(cimSchedule.ID);
                        report.Report.Append("\" - Failed to set reference to DayType: rdfID \"").Append(cimSchedule.DayType.ID).AppendLine(" \" is not mapped to GID!");
                    }
                    rd.AddProperty(new Property(ModelCode.SEASONDAYTYPESCHEDULE_DAYTYPE, gid));
                }

            }
        }

        public static void PopulateRegulationScheduleProperties(FTN.RegulationSchedule cimSchedule, ResourceDescription rd, ImportHelper importHelper, TransformAndLoadReport report)
        {
            if ((cimSchedule != null) && (rd != null))
            {
                // Popuni nasleđena polja iz SeasonDayTypeSchedule -> RegularIntervalSchedule -> BasicIntervalSchedule -> IdentifiedObject
                PowerTransformerConverter.PopulateSeasonDayTypeScheduleProperties(cimSchedule, rd, importHelper, report);

                // RegulatingControl referenca
                if (cimSchedule.RegulatingControlHasValue)
                {
                    long gid = importHelper.GetMappedGID(cimSchedule.RegulatingControl.ID);
                    if (gid < 0)
                    {
                        report.Report.Append("WARNING: Convert ").Append(cimSchedule.GetType().ToString()).Append(" rdfID = \"").Append(cimSchedule.ID);
                        report.Report.Append("\" - Failed to set reference to RegulatingControl: rdfID \"").Append(cimSchedule.RegulatingControl.ID).AppendLine(" \" is not mapped to GID!");
                    }
                    rd.AddProperty(new Property(ModelCode.REGULATIONSCHEDULE_REGULATINGCONTROL, gid));
                }
            }
        }

        public static void PopulateDayTypeProperties(FTN.DayType cimDayType, ResourceDescription rd)
        {
            if ((cimDayType != null) && (rd != null))
            {
                // Popuni nasleđena polja iz IdentifiedObject
                PowerTransformerConverter.PopulateIdentifiedObjectProperties(cimDayType, rd);

            }
        }

        public static void PopulateSwitchProperties(FTN.Switch cimSwitch, ResourceDescription rd)
        {
            if ((cimSwitch != null) && (rd != null))
            {
                // Popuni polja nasleđena iz IdentifiedObject i ConductingEquipment
                PowerTransformerConverter.PopulateConductingEquipmentProperties(cimSwitch, rd);

                // NormalOpen
                if (cimSwitch.NormalOpenHasValue)
                {
                    rd.AddProperty(new Property(ModelCode.SWITCH_NORMALLOPEN, cimSwitch.NormalOpen));
                }

                // Retaind
                if (cimSwitch.RetainedHasValue)
                {
                    rd.AddProperty(new Property(ModelCode.SWITCH_RETAINED, cimSwitch.Retained));
                }

                // SwitchOnCount
                if (cimSwitch.SwitchOnCountHasValue)
                {
                    rd.AddProperty(new Property(ModelCode.SWITCH_SWITCHONCOUNT, cimSwitch.SwitchOnCount));
                }

                // SwitchOnDate
                if (cimSwitch.SwitchOnDateHasValue)
                {
                    rd.AddProperty(new Property(ModelCode.SWITCH_SWITCHONDATE, cimSwitch.SwitchOnDate));
                }
            }
        }

        public static void PopulateTapChangerProperties(FTN.TapChanger cimChanger, ResourceDescription rd)
        {
            if ((cimChanger != null) && (rd != null))
            {
                PowerTransformerConverter.PopulatePowerSystemResourceProperties(cimChanger, rd);
            }
        }

        public static void PopulateTapScheduleProperties(FTN.TapSchedule cimSchedule, ResourceDescription rd, ImportHelper importHelper, TransformAndLoadReport report)
        {
            if ((cimSchedule != null) && (rd != null))
            {
                PowerTransformerConverter.PopulateSeasonDayTypeScheduleProperties(cimSchedule, rd, importHelper, report);

                // DayType referenca
                if (cimSchedule.TapChangerHasValue)
                {
                    long gid = importHelper.GetMappedGID(cimSchedule.TapChanger.ID);
                    if (gid < 0)
                    {
                        report.Report.Append("WARNING: Convert ").Append(cimSchedule.GetType().ToString()).Append(" rdfID = \"").Append(cimSchedule.ID);
                        report.Report.Append("\" - Failed to set reference to DayType: rdfID \"").Append(cimSchedule.TapChanger.ID).AppendLine(" \" is not mapped to GID!");
                    }
                    rd.AddProperty(new Property(ModelCode.TAPSCHEDULE_TAPCHANGER, gid));
                }

            }
        }


        #endregion Populate ResourceDescription

        #region Enums convert

        public static PhaseCode GetDMSPhaseCode(FTN.PhaseCode cimPhase)
        {
            switch (cimPhase)
            {
                case FTN.PhaseCode.A: return PhaseCode.A;
                case FTN.PhaseCode.AB: return PhaseCode.AB;
                case FTN.PhaseCode.ABC: return PhaseCode.ABC;
                case FTN.PhaseCode.ABCN: return PhaseCode.ABCN;
                case FTN.PhaseCode.ABN: return PhaseCode.ABN;
                case FTN.PhaseCode.AC: return PhaseCode.AC;
                case FTN.PhaseCode.ACN: return PhaseCode.ACN;
                case FTN.PhaseCode.AN: return PhaseCode.AN;
                case FTN.PhaseCode.B: return PhaseCode.B;
                case FTN.PhaseCode.BC: return PhaseCode.BC;
                case FTN.PhaseCode.BCN: return PhaseCode.BCN;
                case FTN.PhaseCode.BN: return PhaseCode.BN;
                case FTN.PhaseCode.C: return PhaseCode.C;
                case FTN.PhaseCode.CN: return PhaseCode.CN;
                case FTN.PhaseCode.N: return PhaseCode.N;
                case FTN.PhaseCode.s1: return PhaseCode.s1;
                case FTN.PhaseCode.s12: return PhaseCode.s12;
                case FTN.PhaseCode.s12N: return PhaseCode.s12N;
                case FTN.PhaseCode.s1N: return PhaseCode.s1N;
                case FTN.PhaseCode.s2: return PhaseCode.s2;
                case FTN.PhaseCode.s2N: return PhaseCode.s2N;
                default: return PhaseCode.A;
            }
        }

        // RegulatingControlModeKind
        public static RegulatingControlModeKind GetDMSRegulatingControlModeKind(FTN.RegulatingControlModeKind cimMode)
        {
            switch (cimMode)
            {
                case FTN.RegulatingControlModeKind.activePower: return RegulatingControlModeKind.activePower;
                case FTN.RegulatingControlModeKind.admittance: return RegulatingControlModeKind.admittance;
                case FTN.RegulatingControlModeKind.currentFlow: return RegulatingControlModeKind.currentFlow;
                case FTN.RegulatingControlModeKind.@fixed: return RegulatingControlModeKind.@fixed;
                case FTN.RegulatingControlModeKind.powerFactor: return RegulatingControlModeKind.powerFactor;
                case FTN.RegulatingControlModeKind.reactivePower: return RegulatingControlModeKind.reactivePower;
                case FTN.RegulatingControlModeKind.temperature: return RegulatingControlModeKind.temperature;
                case FTN.RegulatingControlModeKind.timeScheduled: return RegulatingControlModeKind.timeScheduled;
                case FTN.RegulatingControlModeKind.voltage: return RegulatingControlModeKind.voltage;
                default: return RegulatingControlModeKind.voltage;
            }
        }

        // UnitMultiplier
        public static UnitMultiplier GetDMSUnitMultiplier(FTN.UnitMultiplier cimMultiplier)
        {
            switch (cimMultiplier)
            {
                case FTN.UnitMultiplier.G: return UnitMultiplier.G;
                case FTN.UnitMultiplier.M: return UnitMultiplier.M;
                case FTN.UnitMultiplier.T: return UnitMultiplier.T;
                case FTN.UnitMultiplier.c: return UnitMultiplier.c;
                case FTN.UnitMultiplier.d: return UnitMultiplier.d;
                case FTN.UnitMultiplier.k: return UnitMultiplier.k;
                case FTN.UnitMultiplier.m: return UnitMultiplier.m;
                case FTN.UnitMultiplier.micro: return UnitMultiplier.micro;
                case FTN.UnitMultiplier.n: return UnitMultiplier.n;
                case FTN.UnitMultiplier.none: return UnitMultiplier.none;
                case FTN.UnitMultiplier.p: return UnitMultiplier.p;
                default: return UnitMultiplier.none;
            }
        }

        // UnitSymbol
        public static UnitSymbol GetDMSUnitSymbol(FTN.UnitSymbol cimSymbol)
        {
            switch (cimSymbol)
            {
                case FTN.UnitSymbol.A: return UnitSymbol.A;
                case FTN.UnitSymbol.F: return UnitSymbol.F;
                case FTN.UnitSymbol.H: return UnitSymbol.H;
                case FTN.UnitSymbol.Hz: return UnitSymbol.Hz;
                case FTN.UnitSymbol.J: return UnitSymbol.J;
                case FTN.UnitSymbol.N: return UnitSymbol.N;
                case FTN.UnitSymbol.Pa: return UnitSymbol.Pa;
                case FTN.UnitSymbol.S: return UnitSymbol.S;
                case FTN.UnitSymbol.V: return UnitSymbol.V;
                case FTN.UnitSymbol.VA: return UnitSymbol.VA;
                case FTN.UnitSymbol.VAh: return UnitSymbol.VAh;
                case FTN.UnitSymbol.VAr: return UnitSymbol.VAr;
                case FTN.UnitSymbol.VArh: return UnitSymbol.VArh;
                case FTN.UnitSymbol.W: return UnitSymbol.W;
                case FTN.UnitSymbol.Wh: return UnitSymbol.Wh;
                case FTN.UnitSymbol.deg: return UnitSymbol.deg;
                case FTN.UnitSymbol.degC: return UnitSymbol.degC;
                case FTN.UnitSymbol.g: return UnitSymbol.g;
                case FTN.UnitSymbol.h: return UnitSymbol.h;
                case FTN.UnitSymbol.m: return UnitSymbol.m;
                case FTN.UnitSymbol.m2: return UnitSymbol.m2;
                case FTN.UnitSymbol.m3: return UnitSymbol.m3;
                case FTN.UnitSymbol.min: return UnitSymbol.min;
                case FTN.UnitSymbol.none: return UnitSymbol.none;
                case FTN.UnitSymbol.ohm: return UnitSymbol.ohm;
                case FTN.UnitSymbol.rad: return UnitSymbol.rad;
                case FTN.UnitSymbol.s: return UnitSymbol.s;
                default: return UnitSymbol.none;
            }
        }

        #endregion Enums convert
    }
}
