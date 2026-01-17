using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TLVParser
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnParseTLV_Click(object sender, EventArgs e)
        {
            treeView.Nodes.Clear();
            Log("Parsing...");
            System.Windows.Forms.Application.DoEvents();
            try
            {
                var parser = new TlvParser();
                currentRootNodes = parser.Parse(tbTLVHexInput.Text);

                PopulateTree(treeView.Nodes, currentRootNodes, 1);

                treeView.ExpandAll();
                if (treeView.Nodes.Count > 0) treeView.Nodes[0].EnsureVisible();
                Log($"Success. Found {currentRootNodes.Count} root nodes.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Parsing Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Log("Error occurred.");
            }
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            CopyToClipboard();
            Log("Get result from clipboard : ");
            Log(Clipboard.GetText());
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            treeView.Nodes.Clear ();
            rtbLog.Clear();
        }

        private void Log(string text)
        {
            if (String.IsNullOrEmpty(text))
                return;

            rtbLog.Text += text + Environment.NewLine;
            rtbLog.SelectionStart = rtbLog.Text.Length;
            rtbLog.ScrollToCaret();
            rtbLog.Refresh();
        }

        private List<TlvNode> currentRootNodes;
       
        private void PopulateTree(TreeNodeCollection parentCollection, List<TlvNode> tlvNodes, int level)
        {
            foreach (var tlv in tlvNodes)
            {
                TreeNode node = new TreeNode($"[{tlv.Tag}] Length : {tlv.Length} (0x{tlv.Length.ToString("X")}) bytes {tlv.Description}");
                if (tlv.Tag == "00")
                {
                    node.ForeColor = Color.Red;
                }
                else
                {
                    node.ForeColor = GetColorByLevel(level);
                }
                node.NodeFont = new Font(treeView.Font, FontStyle.Bold);

                parentCollection.Add(node);
                if (tlv.Children.Count > 0)
                {
                    PopulateTree(node.Nodes, tlv.Children, level + 1);
                }
                else if (tlv.Value != null && tlv.Value.Length > 0)
                {
                    node.Nodes.Add($"Hex: {tlv.ValueHex}");
                }

            }
        }

        private void CopyToClipboard()
        {
            if (currentRootNodes == null || currentRootNodes.Count == 0) return;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine(tbTLVHexInput.Text.Replace(" ", ""));


            for (int i = 0; i < currentRootNodes.Count; i++)
            {
                bool isLast = (i == currentRootNodes.Count - 1);
                BuildCopyTextWithLines(currentRootNodes[i], sb, "", isLast);
            }


            if (sb.Length > 0)
            {
                Clipboard.SetText(sb.ToString());
                MessageBox.Show("All structured text copied to clipboard!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BuildCopyText(TlvNode node, StringBuilder sb, int indent)
        {
            string spacing = new string(' ', indent * 3);
            sb.AppendLine($"{spacing}{node.Tag} Length : {node.Length} (0x{node.Length.ToString("X")}) bytes {node.Description}");

            if (node.Value != null && node.Value.Length > 0)
            {
                sb.AppendLine($"{spacing}   {node.ValueHex}");
            }

            foreach (var child in node.Children)
            {
                BuildCopyText(child, sb, indent + 1);
            }

        }

        private void BuildCopyTextWithLines(TlvNode node, StringBuilder sb, string indent, bool isLast)
        {
            string marker = isLast ? "└── " : "├── ";

            sb.Append(indent);
            sb.Append(marker);
            sb.Append($"[{node.Tag}] {node.Description} (L={node.Length} 0x{node.Length.ToString("X")} bytes)");
            sb.AppendLine();

            string newIndent = indent + (isLast ? "    " : "│   ");

            if (node.Value != null && node.Value.Length > 0 && node.Children.Count == 0)
            {
                sb.AppendLine($"{newIndent}Value: {node.ValueHex}");
            }

            for (int i = 0; i < node.Children.Count; i++)
            {
                bool childIsLast = (i == node.Children.Count - 1);
                BuildCopyTextWithLines(node.Children[i], sb, newIndent, childIsLast);
            }
        }
        private Color GetColorByLevel(int level)
        {
            switch (level)
            {
                case 1: return Color.Blue;
                case 2: return Color.Green;
                case 3: return Color.Purple;
                case 4: return Color.DarkOrange;
                case 5: return Color.DarkSlateBlue;
                default: return Color.Black;
            }
        }

        public class TlvNode
        {
            public string Tag { get; set; }        // Hex string, e.g., "9F02"
            public int Length { get; set; }        // Integer length
            public byte[] Value { get; set; }      // Raw bytes
            public string Description { get; set; } // From Dictionary
            public bool IsConstructed { get; set; } // Whether parent from other TLV?
            public List<TlvNode> Children { get; set; } = new List<TlvNode>();

            public string ValueHex => BitConverter.ToString(Value).Replace("-", "");
        }

        public class TlvParser
        {
            public List<TlvNode> Parse(string hexString)
            {
                hexString = hexString.Replace(" ", "").Replace("\n", "").Replace("\r", "").Trim();

                if (string.IsNullOrEmpty(hexString)) return new List<TlvNode>();

                byte[] data = HexToByteArray(hexString);
                return ParseRecursive(data, 0, data.Length);
            }

            
            private List<TlvNode> ParseRecursive(byte[] data, int offset, int length)
            {
                var nodes = new List<TlvNode>();
                int end = offset + length;
                int currentOffset = offset;

                while (currentOffset < end)
                {
                    int startLoopOffset = currentOffset;

                    // Cek Padding
                    if (data[currentOffset] == 0x00 || data[currentOffset] == 0xFF)
                    {
                        nodes.Add(new TlvNode { Tag = data[currentOffset].ToString("X2"), Length = 0, Value = new byte[0], Description = "Padding ?" });
                        currentOffset++;
                        continue;
                    }

                    try
                    {
                        int tagStartIndex = currentOffset;
                        byte firstTagByte = data[currentOffset];
                        currentOffset++;

                        // Handle Multi-byte Tag
                        if ((firstTagByte & 0x1F) == 0x1F)
                        {
                            while (currentOffset < end && (data[currentOffset] & 0x80) == 0x80) currentOffset++;
                            currentOffset++;
                        }

                        if (currentOffset >= end) throw new Exception("Truncated tag");

                        byte[] tagBytes = new byte[currentOffset - tagStartIndex];
                        Array.Copy(data, tagStartIndex, tagBytes, 0, tagBytes.Length);
                        string tagHex = BitConverter.ToString(tagBytes).Replace("-", "");

                        bool isConstructed = (firstTagByte & 0x20) == 0x20;

                        // Handle Length
                        int dataLength = 0;
                        byte lenByte = data[currentOffset];
                        currentOffset++;

                        if ((lenByte & 0x80) == 0)
                        {
                            dataLength = lenByte;
                        }
                        else
                        {
                            int numberOfLengthBytes = lenByte & 0x7F;
                            for (int i = 0; i < numberOfLengthBytes; i++)
                            {
                                if (currentOffset >= end) break;
                                dataLength = (dataLength << 8) | data[currentOffset];
                                currentOffset++;
                            }
                        }

                        // Extract Value
                        byte[] valueBytes = new byte[dataLength];
                        int bytesToCopy = Math.Min(dataLength, end - currentOffset);
                        Array.Copy(data, currentOffset, valueBytes, 0, bytesToCopy);
                        currentOffset += bytesToCopy;

                        var node = new TlvNode
                        {
                            Tag = tagHex,
                            Length = dataLength,
                            Value = valueBytes,
                            IsConstructed = isConstructed,
                            //Description = ICAOTagDictionary.GetDescription(tagHex)
                        };

                        if (isConstructed && dataLength > 0)
                        {
                            node.Children = ParseRecursive(valueBytes, 0, valueBytes.Length);

                            // Validasi Sisa Data: Jika total panjang anak < panjang data node ini
                            int totalChildrenLength = CalculateTotalConsumedLength(node.Children);
                            if (totalChildrenLength < dataLength)
                            {
                                int remaining = dataLength - totalChildrenLength;
                                byte[] remainingBytes = new byte[remaining];
                                Array.Copy(valueBytes, totalChildrenLength, remainingBytes, 0, remaining);

                                node.Children.Add(new TlvNode
                                {
                                    Tag = "??",
                                    Length = remaining,
                                    Value = remainingBytes,
                                    Description = "Unknown Data / Sisa Data",
                                    IsConstructed = false
                                });
                            }
                        }

                        nodes.Add(node);
                    }
                    catch
                    {
                        int rem = end - startLoopOffset;
                        byte[] remB = new byte[rem];
                        Array.Copy(data, startLoopOffset, remB, 0, rem);
                        nodes.Add(new TlvNode { Tag = "??", Length = rem, Value = remB, Description = "Unknown/Malformed Data" });
                        break;
                    }
                }
                return nodes;
            }

            private int CalculateTotalConsumedLength(List<TlvNode> nodes)
            {
                int total = 0;
                foreach (var n in nodes)
                {
                    int tagLen = n.Tag.Length / 2;
                    int lenBytes = n.Length < 0x80 ? 1 : (n.Length <= 0xFF ? 2 : (n.Length <= 0xFFFF ? 3 : 4));
                    total += tagLen + lenBytes + n.Value.Length;
                }
                return total;
            }
            private static byte[] HexToByteArray(string hex)
            {
                int NumberChars = hex.Length;
                byte[] bytes = new byte[NumberChars / 2];
                for (int i = 0; i < NumberChars; i += 2)
                    bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
                return bytes;
            }
        }

        public static class TagDictionary
        {
            private static readonly Dictionary<string, string> EMVTags = new Dictionary<string, string>
            {
                { "06", "Object Identifier (OID)" },
                { "4F", "Application Identifier (AID)" },
                { "50", "Application Label" },
                { "57", "Track 2 Equivalent Data" },
                { "5A", "Application Primary Account Number (PAN)" },
                { "6F", "File Control Information (FCI) Template" },
                { "81", "Amount, Authorised (Binary)" },
                { "82", "Application Interchange Profile (AIP)" },
                { "83", "Command Template" },
                { "84", "Dedicated File (DF) Name" },
                { "86", "Issuer Script Command" },
                { "87", "Application Priority Indicator" },
                { "88", "Short File Identifier (SFI)" },
                { "8A", "Authorisation Response Code" },
                { "8C", "Card Risk Management Data Object List 1 (CDOL1)" },
                { "8D", "Card Risk Management Data Object List 2 (CDOL2)" },
                { "8E", "Cardholder Verification Method (CVM) List" },
                { "95", "Terminal Verification Results" },
                { "9A", "Transaction Date" },
                { "9C", "Transaction Type" },
                { "9F02", "Amount, Authorised (Numeric)" },
                { "9F03", "Amount, Other (Numeric)" },
                { "9F10", "Issuer Application Data" },
                { "9F1A", "Terminal Country Code" },
                { "9F26", "Application Cryptogram" },
                { "9F27", "Cryptogram Information Data" },
                { "9F36", "Application Transaction Counter (ATC)" },
                { "9F37", "Unpredictable Number" },
                { "A5", "File Control Information (FCI) Proprietary Template" },
                { "A1", "Unknown (Proprietary Template)" },
                { "A2", "Unknown (Proprietary Template)" }
            };

            public static string GetEMVDescription(string tag)
            {
                return EMVTags.ContainsKey(tag) ? EMVTags[tag] : "Unknown";
            }

            private static readonly Dictionary<string, string> ICAOTags = new Dictionary<string, string>
        {
            // Dasar ICAO 9303 & MRTD Tags
            { "06", "Object Identifier (OID)" },
            { "31", "Card Service Data" },
            { "60", "Application Template" },
            { "61", "Application Information" },
            { "6F", "FCI Template (File Control Information)" },
            
            // Data Groups (DG) sesuai ICAO 9303
            { "61 ", "Data Group 1 (MRZ Data)" },
            { "75", "Data Group 2 (Encoded Face Image)" },
            { "63", "Data Group 3 (Encoded Fingerprint(s))" },
            { "76", "Data Group 4 (Encoded Iris(es))" },
            { "65", "Data Group 5 (Displayed Portrait)" },
            { "66", "Data Group 6 (Reserved for Future Use)" },
            { "67", "Data Group 7 (Signature/Usual Mark Image)" },
            { "68", "Data Group 8 (Data Element(s))" },
            { "69", "Data Group 9 (Data Element(s))" },
            { "6A", "Data Group 10 (Data Element(s))" },
            { "6B", "Data Group 11 (Additional Personal Detail(s))" },
            { "6C", "Data Group 12 (Additional Document Detail(s))" },
            { "6D", "Data Group 13 (Optional Detail(s))" },
            { "6E", "Data Group 14 (Security Options)" },
            { "6F ", "Data Group 15 (Active Authentication Public Key Info)" },
            { "70", "Data Group 16 (Person(s) to Notify)" },
            { "77", "Response Message Template (High Level)" },

            // Security & PKI Tags (LDS - Logical Data Structure)
            { "5F1F", "Certificate Content" },
            { "5F20", "Displayed Name" },
            { "5F24", "Date of Expiry" },
            { "5F25", "Date of Issue" },
            { "5F29", "ICAO Interchange Profile" },
            { "5F37", "Signature (Static/Dynamic)" },
            { "5F38", "Public Key Template (LDS)" },
            { "5F4B", "Cardholder Public Key" },
            
            // CV Certificate & EAC (Extended Access Control)
            { "73", "Directory Discretionary Template" },
            { "7F21", "CV Certificate (Card Verifiable)" },
            { "7F4E", "Certificate Body" },
            { "7F49", "Public Key Template" },
            { "7F4C", "Certificate Holder Authorization (CHA)" },
            { "7F60", "Biometric Information Template" },
            { "A1", "Biometric Header Template" },
            
            // Common Application Tags
            { "82", "Application Interchange Profile (AIP)" },
            { "84", "Dedicated File (DF) Name / AID" },
            { "87", "Application Priority Indicator" },
            { "88", "Short File Identifier (SFI)" }
        };

            public static string GetICAODescription(string tag)
            {
                return ICAOTags.ContainsKey(tag) ? ICAOTags[tag] : "Unknown Tag";
            }
        }
    }
}
