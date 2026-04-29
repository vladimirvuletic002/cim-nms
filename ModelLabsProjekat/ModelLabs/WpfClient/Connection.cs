using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FTN.Common;
using FTN.ServiceContracts;

namespace WpfClient
{
    public class Connection : IDisposable
    {
        private ModelResourcesDesc modelResourceDesc = new ModelResourcesDesc();

        private static NetworkModelGDAProxy gdaQueryProxy = null;

        public NetworkModelGDAProxy GdaQueryProxy
        {
            get { return gdaQueryProxy; }

        }

        public Connection()
        {
            if(gdaQueryProxy == null)
            {
                gdaQueryProxy = new NetworkModelGDAProxy("NetworkModelGDAEndpoint");

                try
                {
                    gdaQueryProxy.Open();
                }
                catch
                {

                }
            }
        }

        public string GetValues(long globalId, List<ModelCode> props)
        {
            ResourceDescription rd = null;
            string ss = "";
            List<ModelCode> properties = new List<ModelCode>();

            try
            {
                short type = ModelCodeHelper.ExtractTypeFromGlobalId(globalId);
                properties = props;

                rd = GdaQueryProxy.GetValues(globalId, properties);
                ss += String.Format("Item with gid: 0x{0:x16}:\n", globalId);

                foreach(Property p in rd.Properties)
                {
                    ss += String.Format("{0} = ", p.Id);
                    switch (p.Type)
                    {
                        case PropertyType.Float:
                            ss += String.Format(" {0}:\n", p.AsFloat());
                            break;
                        case PropertyType.Enum:
                            int rawValue = p.AsEnum();
                            Type enumType = GetEnumTypeForProperty(p.Id);

                            if (enumType != null)
                            {
                                string enumName = Enum.GetName(enumType, rawValue);
                                ss += $"{enumName ?? rawValue.ToString()}\n";
                            }
                            else
                            {
                                ss += $"{rawValue}\n";  // fallback
                            }

                            //ss += String.Format(" {0}:\n", p.AsEnum().ToString());
                            break;
                        case PropertyType.Bool:
                        case PropertyType.Int32:
                        case PropertyType.Int64:
                            if(p.Id == ModelCode.IDOBJ_GID)
                            {
                                ss += String.Format("0x{0:x16}\n", p.AsLong());
                            }
                            else
                            {
                                ss += String.Format("{0}\n", p.AsLong());
                            }
                            break;
                        case PropertyType.DateTime:
                            ss += String.Format("{0}\n", p.AsDateTime());
                            break;
                        case PropertyType.Reference:
                            ss += String.Format("0x{0:x16}\n", p.AsReference());
                            break;
                        case PropertyType.String:
                            if(p.PropertyValue.StringValue == null)
                            {
                                p.PropertyValue.StringValue = String.Empty;
                            }
                            ss += String.Format("{0}\n", p.AsString());
                            break;
                        case PropertyType.ReferenceVector:
                            if(p.AsLongs().Count > 0) {
                                string s = "";
                                for(int j = 0; j < p.AsLongs().Count; j++)
                                {
                                    s += (String.Format("0x{0:x16},\n", p.AsLongs()[j]));
                                }
                                ss += s;
                            }
                            else
                            {
                                ss += ("empty long/reference vector\n");
                            }
                            break;

                        default:
                            throw new Exception("Failed to export Resource Description as XML. Invalid property type.");
                    }
                }
            }
            catch (Exception)
            {

            }

            return ss;

        }


        public string GetExtentValues(DMSType type, List<ModelCode> props)
        {
            int iteratorId = 0;
            List<long> ids = new List<long>();
            string ss = "";
            bool gidBool = true;
            ModelCode modelCode = modelResourceDesc.GetModelCodeFromType(type);

            try
            {
                int numOfResources = 2;
                int resourcesLeft = 0;
                List<ModelCode> properties = props;

                if(props.Contains(ModelCode.IDOBJ_GID) == false)
                {
                    properties.Add(ModelCode.IDOBJ_GID);
                    gidBool = false;
                }

                iteratorId = GdaQueryProxy.GetExtentValues(modelCode, properties);
                resourcesLeft = GdaQueryProxy.IteratorResourcesLeft(iteratorId);
                ss += String.Format("Items with ModelCode: {0}:\n", modelCode.ToString());

                while(resourcesLeft > 0)
                {
                    List<ResourceDescription> rds = GdaQueryProxy.IteratorNext(numOfResources, iteratorId);

                    for(int i=0; i<rds.Count; i++)
                    {
                        ss += String.Format("\tItem with gid: 0x{0:x16}\n", rds[i].Properties.Find(r => r.Id == ModelCode.IDOBJ_GID).AsLong());

                        foreach(Property p in rds[i].Properties)
                        {
                            if(p.Id == ModelCode.IDOBJ_GID && gidBool == false)
                            {

                            }
                            else
                            {
                                ss += String.Format("\t\t{0} = ", p.Id);
                                switch (p.Type)
                                {
                                    case PropertyType.Float:
                                        ss += String.Format(" {0}:\n", p.AsFloat());
                                        break;
                                    case PropertyType.Enum:
                                        int rawValue = p.AsEnum();
                                        Type enumType = GetEnumTypeForProperty(p.Id);

                                        if (enumType != null)
                                        {
                                            string enumName = Enum.GetName(enumType, rawValue);
                                            ss += $"{enumName ?? rawValue.ToString()}\n";
                                        }
                                        else
                                        {
                                            ss += $"{rawValue}\n";  // fallback
                                        }

                                        //ss += String.Format(" {0}:\n", p.AsEnum());
                                        break;
                                    case PropertyType.Bool:
                                    case PropertyType.Int32:
                                    case PropertyType.Int64:
                                        if (p.Id == ModelCode.IDOBJ_GID)
                                        {
                                            ss += String.Format("0x{0:x16}\n", p.AsLong());
                                        }
                                        else
                                        {
                                            ss += String.Format("{0}\n", p.AsLong());
                                        }
                                        break;
                                    case PropertyType.DateTime:
                                        ss += String.Format(" {0}:\n", p.AsDateTime());
                                        break;
                                    case PropertyType.Reference:
                                        ss += String.Format("0x{0:x16}\n", p.AsReference());
                                        break;
                                    case PropertyType.String:
                                        if (p.PropertyValue.StringValue == null)
                                        {
                                            p.PropertyValue.StringValue = String.Empty;
                                        }
                                        ss += String.Format("{0}\n", p.AsString());
                                        break;
                                    case PropertyType.ReferenceVector:
                                        if (p.AsLongs().Count > 0)
                                        {
                                            string s = "";
                                            for (int j = 0; j < p.AsLongs().Count; j++)
                                            {
                                                s += (String.Format("0x{0:x16},\n", p.AsLongs()[j]));
                                            }
                                            ss += s;
                                        }
                                        else
                                        {
                                            ss += ("empty long/reference vector\n");
                                        }
                                        break;

                                    default:
                                        throw new Exception("Failed to export Resource Description as XML. Invalid property type.");
                                }
                            }
                        }
                    }
                    resourcesLeft = GdaQueryProxy.IteratorResourcesLeft(iteratorId);
                }
                GdaQueryProxy.IteratorClose(iteratorId);
            }
            catch (Exception)
            {

            }

            return ss;

        }

        public string GetRelatedValues(long sourceGlobalId, Association association, List<ModelCode> props)
        {
            int numOfResources = 2;
            string ss = "";
            bool gidBool = true;

            try
            {
                List<ModelCode> properties = props;

                if (props.Contains(ModelCode.IDOBJ_GID) == false)
                {
                    properties.Add(ModelCode.IDOBJ_GID);
                    gidBool = false;
                }

                int iteratorId = GdaQueryProxy.GetRelatedValues(sourceGlobalId, properties, association);
                int resourcesLeft = GdaQueryProxy.IteratorResourcesLeft(iteratorId);
                //ss += String.Format("Items with ModelCode: {0}:\n", modelCode.ToString());

                while (resourcesLeft > 0)
                {
                    List<ResourceDescription> rds = GdaQueryProxy.IteratorNext(numOfResources, iteratorId);

                    for (int i = 0; i < rds.Count; i++)
                    {
                        ss += String.Format("\tItem with gid: 0x{0:x16}\n", rds[i].Properties.Find(r => r.Id == ModelCode.IDOBJ_GID).AsLong());

                        foreach (Property p in rds[i].Properties)
                        {
                            if (p.Id == ModelCode.IDOBJ_GID && gidBool == false)
                            {

                            }
                            else
                            {
                                ss += String.Format("\t\t{0} = ", p.Id);
                                switch (p.Type)
                                {
                                    case PropertyType.Float:
                                        ss += String.Format(" {0}:\n", p.AsFloat());
                                        break;
                                    case PropertyType.Enum:
                                        int rawValue = p.AsEnum();
                                        Type enumType = GetEnumTypeForProperty(p.Id);

                                        if (enumType != null)
                                        {
                                            string enumName = Enum.GetName(enumType, rawValue);
                                            ss += $"{enumName ?? rawValue.ToString()}\n";
                                        }
                                        else
                                        {
                                            ss += $"{rawValue}\n";  // fallback
                                        }

                                        //ss += String.Format(" {0}:\n", p.AsEnum());
                                        break;
                                    case PropertyType.Bool:
                                    case PropertyType.Int32:
                                    case PropertyType.Int64:
                                        if (p.Id == ModelCode.IDOBJ_GID)
                                        {
                                            ss += String.Format("0x{0:x16}\n", p.AsLong());
                                        }
                                        else
                                        {
                                            ss += String.Format("{0}\n", p.AsLong());
                                        }
                                        break;
                                    case PropertyType.Reference:
                                        ss += String.Format("0x{0:x16}\n", p.AsReference());
                                        break;
                                    case PropertyType.String:
                                        if (p.PropertyValue.StringValue == null)
                                        {
                                            p.PropertyValue.StringValue = String.Empty;
                                        }
                                        ss += String.Format("{0}\n", p.AsString());
                                        break;
                                    case PropertyType.DateTime:
                                        ss += String.Format(" {0}\n", p.AsDateTime());
                                        break;
                                    case PropertyType.ReferenceVector:
                                        if (p.AsLongs().Count > 0)
                                        {
                                            string s = "";
                                            for (int j = 0; j < p.AsLongs().Count; j++)
                                            {
                                                s += (String.Format("0x{0:x16},\n", p.AsLongs()[j]));
                                            }
                                            ss += s;
                                        }
                                        else
                                        {
                                            ss += ("empty long/reference vector\n");
                                        }
                                        break;

                                    default:
                                        throw new Exception("Failed to export Resource Description as XML. Invalid property type.");
                                }
                            }
                        }
                    }
                    resourcesLeft = GdaQueryProxy.IteratorResourcesLeft(iteratorId);
                }
                GdaQueryProxy.IteratorClose(iteratorId);
            }
            catch (Exception)
            {

            }

            return ss;
        }

        public List<DMSType> GetAllDMSTypes()
        {
            List<DMSType> dms = new List<DMSType>();

            try
            {
                foreach(DMSType type in Enum.GetValues(typeof(DMSType)))
                {
                    //string typeStr = type.ToString();
                    if(type != DMSType.MASK_TYPE)
                        dms.Add(type);
                }
            }
            catch (Exception)
            {
                throw;
            }

            return dms;

        }

        public List<long> GetAllGids(){
            ModelResourcesDesc modelResDesc = new ModelResourcesDesc();
            List<ModelCode> properties = new List<ModelCode>();
            List<long> ids = new List<long>();

            int iteratorId = 0;
            int numOfRes = 1000;
            DMSType currType = 0;
            properties.Add(ModelCode.IDOBJ_GID);
            try
            {
                foreach(DMSType type in Enum.GetValues(typeof(DMSType)))
                {
                    currType = type;

                    if(type != DMSType.MASK_TYPE)
                    {
                        iteratorId = GdaQueryProxy.GetExtentValues(modelResDesc.GetModelCodeFromType(type), properties);
                        int count = GdaQueryProxy.IteratorResourcesLeft(iteratorId);

                        while(count > 0)
                        {
                            List<ResourceDescription> rds = GdaQueryProxy.IteratorNext(numOfRes, iteratorId);

                            for(int i=0; i<rds.Count; i++)
                            {
                                ids.Add(rds[i].Id);
                            }

                            count = GdaQueryProxy.IteratorResourcesLeft(iteratorId);
                        }

                        bool ok = GdaQueryProxy.IteratorClose(iteratorId);

                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return ids;
        }

        private Type GetEnumTypeForProperty(ModelCode mc)
        {
            switch (mc)
            {
                case ModelCode.REGULATINGCONTROL_MODE:
                    return typeof(RegulatingControlModeKind);

                case ModelCode.REGULATINGCONTROL_MONITOREDPHASE:
                    return typeof(PhaseCode);

                case ModelCode.BASICINTERVALSCHEDULE_VALUE1MULTIPLIER:
                case ModelCode.BASICINTERVALSCHEDULE_VALUE2MULTIPLIER:
                    return typeof(UnitMultiplier);

                case ModelCode.BASICINTERVALSCHEDULE_VALUE1UNIT:
                case ModelCode.BASICINTERVALSCHEDULE_VALUE2UNIT:
                    return typeof(UnitSymbol);

                default:
                    return null; // unknown enum
            }
        }


        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
