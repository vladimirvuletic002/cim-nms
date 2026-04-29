using System;
using System.Collections.Generic;
using CIM.Model;
using FTN.Common;
using FTN.ESI.SIMES.CIM.CIMAdapter.Manager;

namespace FTN.ESI.SIMES.CIM.CIMAdapter.Importer
{
	/// <summary>
	/// PowerTransformerImporter
	/// </summary>
	public class PowerTransformerImporter
	{
		/// <summary> Singleton </summary>
		private static PowerTransformerImporter ptImporter = null;
		private static object singletoneLock = new object();

		private ConcreteModel concreteModel;
		private Delta delta;
		private ImportHelper importHelper;
		private TransformAndLoadReport report;


		#region Properties
		public static PowerTransformerImporter Instance
		{
			get
			{
				if (ptImporter == null)
				{
					lock (singletoneLock)
					{
						if (ptImporter == null)
						{
							ptImporter = new PowerTransformerImporter();
							ptImporter.Reset();
						}
					}
				}
				return ptImporter;
			}
		}

		public Delta NMSDelta
		{
			get 
			{
				return delta;
			}
		}
		#endregion Properties


		public void Reset()
		{
			concreteModel = null;
			delta = new Delta();
			importHelper = new ImportHelper();
			report = null;
		}

		public TransformAndLoadReport CreateNMSDelta(ConcreteModel cimConcreteModel)
		{
			LogManager.Log("Importing PowerTransformer Elements...", LogLevel.Info);
			report = new TransformAndLoadReport();
			concreteModel = cimConcreteModel;
			delta.ClearDeltaOperations();

			if ((concreteModel != null) && (concreteModel.ModelMap != null))
			{
				try
				{
					// convert into DMS elements
					ConvertModelAndPopulateDelta();
				}
				catch (Exception ex)
				{
					string message = string.Format("{0} - ERROR in data import - {1}", DateTime.Now, ex.Message);
					LogManager.Log(message);
					report.Report.AppendLine(ex.Message);
					report.Success = false;
				}
			}
			LogManager.Log("Importing PowerTransformer Elements - END.", LogLevel.Info);
			return report;
		}

		/// <summary>
		/// Method performs conversion of network elements from CIM based concrete model into DMS model.
		/// </summary>
		private void ConvertModelAndPopulateDelta()
		{
			LogManager.Log("Loading elements and creating delta...", LogLevel.Info);

            //// import all concrete model types (DMSType enum)

            ImportRegulatingControl();
            ImportDayType();
            ImportTapChanger();
            ImportTapSchedule();
            ImportRegulationSchedule();
            ImportSwitch();
            ImportRegularTimePoint();

            /*ImportBaseVoltages();
			ImportLocations();
			ImportPowerTransformers();
			ImportTransformerWindings();
			ImportWindingTests(); */

            LogManager.Log("Loading elements and creating delta completed.", LogLevel.Info);
		}

        #region Import
        private void ImportRegularTimePoint()
        {
            SortedDictionary<string, object> cimBaseVoltages = concreteModel.GetAllObjectsOfType("FTN.RegularTimePoint");
            if (cimBaseVoltages != null)
            {
                foreach (KeyValuePair<string, object> cimBaseVoltagePair in cimBaseVoltages)
                {
                    FTN.RegularTimePoint cimBaseVoltage = cimBaseVoltagePair.Value as FTN.RegularTimePoint;


                    ResourceDescription rd = CreateRegularTimePointResourceDescription(cimBaseVoltage);
                    if (rd != null)
                    {
                        delta.AddDeltaOperation(DeltaOpType.Insert, rd, true);
                        report.Report.Append("RegularTimePoint ID = ").Append(cimBaseVoltage.ID).Append(" SUCCESSFULLY converted to GID = ").AppendLine(rd.Id.ToString());
                    }
                    else
                    {
                        report.Report.Append("RegularTimePoint ID = ").Append(cimBaseVoltage.ID).AppendLine(" FAILED to be converted");
                    }
                }
                report.Report.AppendLine();
            }
        }

        private ResourceDescription CreateRegularTimePointResourceDescription(FTN.RegularTimePoint cimBaseVoltage)
        {
            ResourceDescription rd = null;
            if (cimBaseVoltage != null)
            {
                long gid = ModelCodeHelper.CreateGlobalId(0, (short)DMSType.REGULARTIMEPOINT, importHelper.CheckOutIndexForDMSType(DMSType.REGULARTIMEPOINT));
                rd = new ResourceDescription(gid);
                importHelper.DefineIDMapping(cimBaseVoltage.ID, gid);

                ////populate ResourceDescription
                PowerTransformerConverter.PopulateRegularTimePointProperties(cimBaseVoltage, rd, importHelper, report);
            }
            return rd;
        }

        private void ImportRegulationSchedule()
        {
            SortedDictionary<string, object> cimBaseVoltages = concreteModel.GetAllObjectsOfType("FTN.RegulationSchedule");
            if (cimBaseVoltages != null)
            {
                foreach (KeyValuePair<string, object> cimBaseVoltagePair in cimBaseVoltages)
                {
                    FTN.RegulationSchedule cimBaseVoltage = cimBaseVoltagePair.Value as FTN.RegulationSchedule;


                    ResourceDescription rd = CreateRegulationScheduleResourceDescription(cimBaseVoltage);
                    if (rd != null)
                    {
                        delta.AddDeltaOperation(DeltaOpType.Insert, rd, true);
                        report.Report.Append("Regulation Schedule ID = ").Append(cimBaseVoltage.ID).Append(" SUCCESSFULLY converted to GID = ").AppendLine(rd.Id.ToString());
                    }
                    else
                    {
                        report.Report.Append("Regulation Schedule ID = ").Append(cimBaseVoltage.ID).AppendLine(" FAILED to be converted");
                    }
                }
                report.Report.AppendLine();
            }
        }

        private ResourceDescription CreateRegulationScheduleResourceDescription(FTN.RegulationSchedule cimBaseVoltage)
        {
            ResourceDescription rd = null;
            if (cimBaseVoltage != null)
            {
                long gid = ModelCodeHelper.CreateGlobalId(0, (short)DMSType.REGULATIONSCHEDULE, importHelper.CheckOutIndexForDMSType(DMSType.REGULATIONSCHEDULE));
                rd = new ResourceDescription(gid);
                importHelper.DefineIDMapping(cimBaseVoltage.ID, gid);

                ////populate ResourceDescription
                PowerTransformerConverter.PopulateRegulationScheduleProperties(cimBaseVoltage, rd, importHelper, report);
            }
            return rd;
        }

        private void ImportDayType()
        {
            SortedDictionary<string, object> cimBaseVoltages = concreteModel.GetAllObjectsOfType("FTN.DayType");
            if (cimBaseVoltages != null)
            {
                foreach (KeyValuePair<string, object> cimBaseVoltagePair in cimBaseVoltages)
                {
                    FTN.DayType cimBaseVoltage = cimBaseVoltagePair.Value as FTN.DayType;


                    ResourceDescription rd = CreateDayTypeResourceDescription(cimBaseVoltage);
                    if (rd != null)
                    {
                        delta.AddDeltaOperation(DeltaOpType.Insert, rd, true);
                        report.Report.Append("DayType ID = ").Append(cimBaseVoltage.ID).Append(" SUCCESSFULLY converted to GID = ").AppendLine(rd.Id.ToString());
                    }
                    else
                    {
                        report.Report.Append("DayType ID = ").Append(cimBaseVoltage.ID).AppendLine(" FAILED to be converted");
                    }
                }
                report.Report.AppendLine();
            }
        }

        private ResourceDescription CreateDayTypeResourceDescription(FTN.DayType cimBaseVoltage)
        {
            ResourceDescription rd = null;
            if (cimBaseVoltage != null)
            {
                long gid = ModelCodeHelper.CreateGlobalId(0, (short)DMSType.DAYTYPE, importHelper.CheckOutIndexForDMSType(DMSType.DAYTYPE));
                rd = new ResourceDescription(gid);
                importHelper.DefineIDMapping(cimBaseVoltage.ID, gid);

                ////populate ResourceDescription
                PowerTransformerConverter.PopulateDayTypeProperties(cimBaseVoltage, rd);
            }
            return rd;
        }

        private void ImportRegulatingControl()
        {
            SortedDictionary<string, object> cimBaseVoltages = concreteModel.GetAllObjectsOfType("FTN.RegulatingControl");
            if (cimBaseVoltages != null)
            {
                foreach (KeyValuePair<string, object> cimBaseVoltagePair in cimBaseVoltages)
                {
                    FTN.RegulatingControl cimBaseVoltage = cimBaseVoltagePair.Value as FTN.RegulatingControl;


                    ResourceDescription rd = CreateRegulatingControlResourceDescription(cimBaseVoltage);
                    if (rd != null)
                    {
                        delta.AddDeltaOperation(DeltaOpType.Insert, rd, true);
                        report.Report.Append("RegulatingControl ID = ").Append(cimBaseVoltage.ID).Append(" SUCCESSFULLY converted to GID = ").AppendLine(rd.Id.ToString());
                    }
                    else
                    {
                        report.Report.Append("RegulatingControl ID = ").Append(cimBaseVoltage.ID).AppendLine(" FAILED to be converted");
                    }
                }
                report.Report.AppendLine();
            }
        }

        private ResourceDescription CreateRegulatingControlResourceDescription(FTN.RegulatingControl cimBaseVoltage)
        {
            ResourceDescription rd = null;
            if (cimBaseVoltage != null)
            {
                long gid = ModelCodeHelper.CreateGlobalId(0, (short)DMSType.REGULATINGCONTROL, importHelper.CheckOutIndexForDMSType(DMSType.REGULATINGCONTROL));
                rd = new ResourceDescription(gid);
                importHelper.DefineIDMapping(cimBaseVoltage.ID, gid);

                ////populate ResourceDescription
                PowerTransformerConverter.PopulateRegulatingControlProperties(cimBaseVoltage, rd);
            }
            return rd;
        }

        private void ImportSwitch()
        {
            SortedDictionary<string, object> cimBaseVoltages = concreteModel.GetAllObjectsOfType("FTN.Switch");
            if (cimBaseVoltages != null)
            {
                foreach (KeyValuePair<string, object> cimBaseVoltagePair in cimBaseVoltages)
                {
                    FTN.Switch cimBaseVoltage = cimBaseVoltagePair.Value as FTN.Switch;


                    ResourceDescription rd = CreateSwitchResourceDescription(cimBaseVoltage);
                    if (rd != null)
                    {
                        delta.AddDeltaOperation(DeltaOpType.Insert, rd, true);
                        report.Report.Append("Switch ID = ").Append(cimBaseVoltage.ID).Append(" SUCCESSFULLY converted to GID = ").AppendLine(rd.Id.ToString());
                    }
                    else
                    {
                        report.Report.Append("Switch ID = ").Append(cimBaseVoltage.ID).AppendLine(" FAILED to be converted");
                    }
                }
                report.Report.AppendLine();
            }
        }

        private ResourceDescription CreateSwitchResourceDescription(FTN.Switch cimBaseVoltage)
        {
            ResourceDescription rd = null;
            if (cimBaseVoltage != null)
            {
                long gid = ModelCodeHelper.CreateGlobalId(0, (short)DMSType.SWITCH, importHelper.CheckOutIndexForDMSType(DMSType.SWITCH));
                rd = new ResourceDescription(gid);
                importHelper.DefineIDMapping(cimBaseVoltage.ID, gid);

                ////populate ResourceDescription
                PowerTransformerConverter.PopulateSwitchProperties(cimBaseVoltage, rd);
            }
            return rd;
        }

        private void ImportTapChanger()
        {
            SortedDictionary<string, object> cimBaseVoltages = concreteModel.GetAllObjectsOfType("FTN.TapChanger");
            if (cimBaseVoltages != null)
            {
                foreach (KeyValuePair<string, object> cimBaseVoltagePair in cimBaseVoltages)
                {
                    FTN.TapChanger cimBaseVoltage = cimBaseVoltagePair.Value as FTN.TapChanger;


                    ResourceDescription rd = CreateTapChangerResourceDescription(cimBaseVoltage);
                    if (rd != null)
                    {
                        delta.AddDeltaOperation(DeltaOpType.Insert, rd, true);
                        report.Report.Append("Tap Changer ID = ").Append(cimBaseVoltage.ID).Append(" SUCCESSFULLY converted to GID = ").AppendLine(rd.Id.ToString());
                    }
                    else
                    {
                        report.Report.Append("Tap Changer ID = ").Append(cimBaseVoltage.ID).AppendLine(" FAILED to be converted");
                    }
                }
                report.Report.AppendLine();
            }
        }

        private ResourceDescription CreateTapChangerResourceDescription(FTN.TapChanger cimBaseVoltage)
        {
            ResourceDescription rd = null;
            if (cimBaseVoltage != null)
            {
                long gid = ModelCodeHelper.CreateGlobalId(0, (short)DMSType.TAPCHANGER, importHelper.CheckOutIndexForDMSType(DMSType.TAPCHANGER));
                rd = new ResourceDescription(gid);
                importHelper.DefineIDMapping(cimBaseVoltage.ID, gid);

                ////populate ResourceDescription
                PowerTransformerConverter.PopulateTapChangerProperties(cimBaseVoltage, rd);
            }
            return rd;
        }

        private void ImportTapSchedule()
        {
            SortedDictionary<string, object> cimBaseVoltages = concreteModel.GetAllObjectsOfType("FTN.TapSchedule");
            if (cimBaseVoltages != null)
            {
                foreach (KeyValuePair<string, object> cimBaseVoltagePair in cimBaseVoltages)
                {
                    FTN.TapSchedule cimBaseVoltage = cimBaseVoltagePair.Value as FTN.TapSchedule;


                    ResourceDescription rd = CreateTapScheduleResourceDescription(cimBaseVoltage);
                    if (rd != null)
                    {
                        delta.AddDeltaOperation(DeltaOpType.Insert, rd, true);
                        report.Report.Append("Tap Schedule ID = ").Append(cimBaseVoltage.ID).Append(" SUCCESSFULLY converted to GID = ").AppendLine(rd.Id.ToString());
                    }
                    else
                    {
                        report.Report.Append("Tap Schedule ID = ").Append(cimBaseVoltage.ID).AppendLine(" FAILED to be converted");
                    }
                }
                report.Report.AppendLine();
            }
        }

        private ResourceDescription CreateTapScheduleResourceDescription(FTN.TapSchedule cimBaseVoltage)
        {
            ResourceDescription rd = null;
            if (cimBaseVoltage != null)
            {
                long gid = ModelCodeHelper.CreateGlobalId(0, (short)DMSType.TAPSCHEDULE, importHelper.CheckOutIndexForDMSType(DMSType.TAPSCHEDULE));
                rd = new ResourceDescription(gid);
                importHelper.DefineIDMapping(cimBaseVoltage.ID, gid);

                ////populate ResourceDescription
                PowerTransformerConverter.PopulateTapScheduleProperties(cimBaseVoltage, rd, importHelper, report);
            }
            return rd;
        }

        #endregion Import
    }
}

