using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace AspelSignXmlCo
{
    internal sealed class CustomIdSigned : SignedXml
    {
        XmlElement obj = null;
        public CustomIdSigned(XmlDocument xml)
            : base(xml)
        {
        }

        public CustomIdSigned(XmlElement xmlElement)
            : base(xmlElement)
        {

        }

        public override XmlElement GetIdElement(XmlDocument doc, string id)
        {
            XmlElement res = base.GetIdElement(doc, id);

            if (res != null)
                return res;

            else if (String.Compare(id, this.KeyInfo.Id, StringComparison.OrdinalIgnoreCase) == 0)
            {
                var keyInfoNode = this.KeyInfo.GetXml();
                SetPrefix("ds", keyInfoNode);
                return keyInfoNode;
            }

            else
            {
                XmlElement node = null;
                XmlNode nodoProperties = null;
                foreach (DataObject dataobject in this.Signature.ObjectList)
                {
                    nodoProperties = dataobject.GetXml().SelectSingleNode("//*[@Id = '" + id + "']");
                    if (nodoProperties != null)
                    {
                        node = (XmlElement)nodoProperties;
                    }

                }
                return node;
            }
        }
          

        public void ComputeSignature(string prefix)
        {
            this.BuildDigestedReferences();
            AsymmetricAlgorithm signingKey = this.SigningKey;
            if (signingKey == null)
            {
                throw new CryptographicException("Cryptography_Xml_LoadKeyFailed");
            }
            if (this.SignedInfo.SignatureMethod == null)
            {
                if (!(signingKey is DSA))
                {
                    if (!(signingKey is RSA))
                    {
                        throw new CryptographicException("Cryptography_Xml_CreatedKeyFailed");
                    }
                    if (this.SignedInfo.SignatureMethod == null)
                    {
                        this.SignedInfo.SignatureMethod = "http://www.w3.org/2000/09/xmldsig#rsa-sha1";
                    }
                }
                else
                {
                    this.SignedInfo.SignatureMethod = "http://www.w3.org/2000/09/xmldsig#dsa-sha1";
                }
            }
            SignatureDescription description = CryptoConfig.CreateFromName(this.SignedInfo.SignatureMethod) as SignatureDescription;
            if (description == null)
            {
                throw new CryptographicException("Cryptography_Xml_SignatureDescriptionNotCreated");
            }
            HashAlgorithm hash = description.CreateDigest();
            if (hash == null)
            {
                throw new CryptographicException("Cryptography_Xml_CreateHashAlgorithmFailed");
            }
            this.GetC14NDigest(hash, prefix);
            this.m_signature.SignatureValue = description.CreateFormatter(signingKey).CreateSignature(hash);
        }

        public XmlElement GetXml(string prefix)
        {
            XmlElement e = this.GetXml();
            SetPrefix(prefix, e);
            return e;
        }

        //Invocar por reflexión al método privado SignedXml.BuildDigestedReferences
        private void BuildDigestedReferences()
        {
            Type t = typeof(SignedXml);
            MethodInfo m = t.GetMethod("BuildDigestedReferences", BindingFlags.NonPublic | BindingFlags.Instance);
            m.Invoke(this, new object[] { });
        }

        private byte[] GetC14NDigest(HashAlgorithm hash, string prefix)
        {        

            XmlDocument document = new XmlDocument();
            document.PreserveWhitespace = false;
            XmlElement e = this.SignedInfo.GetXml();
            document.AppendChild(document.ImportNode(e, true));
            
            Transform canonicalizationMethodObject = this.SignedInfo.CanonicalizationMethodObject;
            
            SetPrefix(prefix, document.DocumentElement); //Stablish prefix before getting the has otherwise the signature won't be valid
            canonicalizationMethodObject.LoadInput(document);
            return canonicalizationMethodObject.GetDigestedOutput(hash);
        }

        private void SetPrefix(String prefix, XmlNode node)
        {
            foreach (XmlNode n in node.ChildNodes)
            {
                if (n.Name != "xades:QualifyingProperties")
                    SetPrefix(prefix, n);
            }

            node.Prefix = prefix;
        }
    }
}
