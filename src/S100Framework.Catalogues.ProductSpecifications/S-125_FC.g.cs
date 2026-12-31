using System;
using System.Text.Json.Serialization;

#nullable enable
#pragma warning disable CS8981 // The type name only contains lower-cased ascii characters. Such names may become reserved for the language.

namespace S100FC.S125.SimpleAttributes
{
	/// <summary>
	/// The location of a fragment of text or other information in a support file.
	/// </summary>
	public class fileLocator : S100FC.TextAttribute
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(fileLocator);
		[JsonIgnore]
		public override string S100FC_name => "File Locator";
		[JsonIgnore]
		public override int sourceIdentifier => fileLocator._sourceIdentifier;
		public const int _sourceIdentifier = 1157;

		public static implicit operator fileLocator(String? value) => new fileLocator { value = value };
	}

	/// <summary>
	/// The process of deploying and activating a new Aid to Navigation (AtoN), ensuring that it is properly installed and operational.
	/// </summary>
	public class atonCommissioning : S100FC.EnumerationAttribute
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(atonCommissioning);
		[JsonIgnore]
		public override string S100FC_name => "Aton Commissioning";
		[JsonIgnore]
		public override int sourceIdentifier => atonCommissioning._sourceIdentifier;
		public const int _sourceIdentifier = 0;
		public atonCommissioning() {}
		[JsonIgnore]
		public override listedValue[] listedValues => [
				new listedValue("Buoy Establishment", "A new buoy has been or will be established.",1),
				new listedValue("Light Establishment", "A new light has been or will be established.",2),
				new listedValue("Beacon Establishment", "A new beacon has been or will be established.",3),
				new listedValue("Audible Signal Establishment", "A new audible signal (device activated by e.g. sea state or wind, irrespective of visibility) has been or will be established.",4),
				new listedValue("Fog Signal Establishment", "A new fog signal has been or will be established.",5),
				new listedValue("AIS Transmitter Establishment", "A new AIS site has been or will be established.",6),
				new listedValue("V-AIS Establishment", "A new V-AIS has been or will be established.",7),
				new listedValue("RACON Establishment", "A new RACON has been or will be established.",8),
				new listedValue("DGPS Station Establishment", "A new DGPS station has been or will be established.",9),
				new listedValue("ELORAN Station Establishment", "A new eLORAN station has been or will be established.",10),
				new listedValue("DGLONASS Station Establishment", "A new DGLONASS station has been or will be established.",11),
				new listedValue("E-Chayka Station Establishment", "A new e-Chayka station has been or will be established.",12),
				new listedValue("EGNOS Station Establishment", "A new EGNOS station has been or will be established.",13),
			];

		public static implicit operator atonCommissioning(int? value) => new atonCommissioning { value = value };
	}

	/// <summary>
	/// The process of decommissioning and physically removing an AtoN from its designated location, either temporarily or permanently.
	/// </summary>
	public class atonRemoval : S100FC.EnumerationAttribute
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(atonRemoval);
		[JsonIgnore]
		public override string S100FC_name => "Aton Removal";
		[JsonIgnore]
		public override int sourceIdentifier => atonRemoval._sourceIdentifier;
		public const int _sourceIdentifier = 0;
		public atonRemoval() {}
		[JsonIgnore]
		public override listedValue[] listedValues => [
				new listedValue("Buoy Removal", "Buoy has been or will be permanently removed from service.",1),
				new listedValue("Buoy Temporary Removal", "Buoy has been or will be temporarily removed from service.",2),
				new listedValue("Light Removal", "Light has been or will be permanently removed from service.",3),
				new listedValue("Light Temporary Removal", "Light has been or will be temporarily removed from service.",4),
				new listedValue("Beacon Removal", "Beacon has been or will be permanently removed from service.",5),
				new listedValue("Beacon Temporary Removal", "Beacon has been or will be temporarily removed from service.",6),
				new listedValue("Fog Signal Removal", "Fog signal has been or will be permanently removed from service.",7),
				new listedValue("Fog Signal Temporary Removal", "Fog signal has been or will be temporarily removed from service.",8),
				new listedValue("Audible Signal Removal", "Audible signal (device activated by e.g. sea state or wind, irrespective of visibility) has been or will be permanently removed from service.",9),
				new listedValue("Audible Signal Temporary Removal", "Audible signal (device activated by e.g. sea state or wind, irrespective of visibility) has been or will be temporarily removed from service.",10),
				new listedValue("AIS Transmitter Removal", "AIS transmitter has been or will be permanently removed from service.",11),
				new listedValue("AIS Transmitter Temporary Removal", "AIS transmitter has been or will be temporarily removed from service.",12),
				new listedValue("V-AIS Removal", "V-AIS has been or will be permanently removed from service.",13),
				new listedValue("V-AIS Temporary Removal", "V-AIS has been or will be temporarily removed from service.",14),
				new listedValue("RACON Removal", "RACON has been or will be permanently removed from service.",15),
				new listedValue("RACON Temporary Removal", "RACON has been or will be temporarily removed from service.",16),
				new listedValue("DGPS Station Removal", "DGPS station has been or will be permanently removed from service.",17),
				new listedValue("DGPS Station Temporary Removal", "DGPS station has been or will be temporarily removed from service.",18),
				new listedValue("EGNOS Station Removal", "EGNOS station has been or will be permanently removed from service.",19),
				new listedValue("EGNOS Station Temporary Removal", "EGNOS station has been or will be temporarily removed from service.",20),
				new listedValue("LORAN C Station Removal", "LORAN C station has been or will be permanently removed from service.",21),
				new listedValue("LORAN C Station Temporary Removal", "LORAN C station has been or will be temporarily removed from service.",22),
				new listedValue("ELORAN Station Temporary Removal", "The eLORAN station has been or will be temporarily removed from service.",24),
				new listedValue("Chayka Station Removal", "Chayka station has been or will be permanently removed from service.",25),
				new listedValue("Chayka Station Temporary Removal", "Chayka station has been or will be temporarily removed from service.",26),
				new listedValue("E-Chayka Station Removal", "The e-Chayka station has been or will be permanently removed from service.",27),
			];

		public static implicit operator atonRemoval(int? value) => new atonRemoval { value = value };
	}

	/// <summary>
	/// The act of swapping an existing AtoN with a new or upgraded unit, either due to maintenance needs or technological improvements.
	/// </summary>
	public class atonReplacement : S100FC.EnumerationAttribute
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(atonReplacement);
		[JsonIgnore]
		public override string S100FC_name => "Aton Replacement";
		[JsonIgnore]
		public override int sourceIdentifier => atonReplacement._sourceIdentifier;
		public const int _sourceIdentifier = 0;
		public atonReplacement() {}
		[JsonIgnore]
		public override listedValue[] listedValues => [
				new listedValue("Buoy Change", "The characteristics of the buoy have been or will be changed.",1),
				new listedValue("Buoy Temporary Change", "The characteristics of the buoy have been or will be temporarily changed.",2),
				new listedValue("Light Change", "The characteristics of the light have been or will be changed.",3),
				new listedValue("Light Temporary Change", "The characteristics of the light have been or will be temporarily changed.",4),
				new listedValue("Sector Light Change", "The characteristics of the sector light have been or will be changed.",5),
				new listedValue("Sector Light Temporary Change", "The characteristics of the sector light have been or will be temporarily changed.",6),
				new listedValue("Beacon Change", "The characteristics of the beacon have been or will be changed.",7),
				new listedValue("Beacon Temporary Change", "The characteristics of the beacon have been or will be temporarily changed.",8),
				new listedValue("Fog Signal Change", "The characteristics of the fog signal have been or will be changed.",9),
				new listedValue("Fog Signal Temporary Change", "The characteristics of the fog signal have been or will be temporarily changed.",10),
				new listedValue("Audible Signal Change", "The characteristics of the audible signal (device activated by e.g. sea state or wind, irrespective of visibility) have been or will be changed.",11),
				new listedValue("Audible Signal Temporary Change", "The characteristics of the audible signal (device activated by e.g. sea state or wind, irrespective of visibility) have been or will be temporarily changed.",12),
				new listedValue("V-AIS Change", "The characteristics of the V-AIS have been or will be changed.",13),
				new listedValue("V-AIS Temporary Change", "The characteristics of the V-AIS have been or will be temporarily changed.",14),
				new listedValue("RACON Change", "The characteristics of the RACON have been or will be changed.",15),
				new listedValue("RACON Temporary Change", "The characteristics of the RACON have been or will be temporarily changed.",16),
			];

		public static implicit operator atonReplacement(int? value) => new atonReplacement { value = value };
	}

	/// <summary>
	/// Modifications or updates to fixed AtoNs, such as lighthouses or beacons, which are permanently positioned.
	/// </summary>
	public class fixedAtonChange : S100FC.EnumerationAttribute
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(fixedAtonChange);
		[JsonIgnore]
		public override string S100FC_name => "Fixed Aton Change";
		[JsonIgnore]
		public override int sourceIdentifier => fixedAtonChange._sourceIdentifier;
		public const int _sourceIdentifier = 0;
		public fixedAtonChange() {}
		[JsonIgnore]
		public override listedValue[] listedValues => [
				new listedValue("Beacon Missing", "No beacon at the advertised position.",1),
				new listedValue("Beacon Damaged", "The beacon has sustained damage due to external factors (wind, sea state, collision with a vessel).",2),
				new listedValue("Lighted Beacon - Light Unlit", "The light of the beacon is extinguished.",3),
				new listedValue("Lighted Beacon - Light Unreliable", "The operation of the light on the beacon is unreliable due to technical problems.",4),
				new listedValue("Lighted Beacon - Light Not Synchronized", "The light on the beacon is no longer synchronized with another light or group of lights.",5),
				new listedValue("Lighted Beacon - Light Damaged", "The light on the beacon is damaged due to external factors (wind, sea state, collision with a vessel).",6),
				new listedValue("Beacon Topmark Missing", "The topmark of the beacon is missing.",7),
				new listedValue("Beacon Topmark Damaged", "The topmark of the beacon is damaged due to external factors (wind, sea state, collision with a vessel).",8),
				new listedValue("Beacon Daymark Unreliable", "Colour of the beacon daymark is not visible due to damage or fading of colours (out of tolerance with colour recommendations).",9),
				new listedValue("Floodlit Beacon - Unlit", "The flood light illuminating the beacon is inoperative.",10),
				new listedValue("Beacon Restored To Normal", "The beacon has been restored to normal condition.",11),
			];

		public static implicit operator fixedAtonChange(int? value) => new fixedAtonChange { value = value };
	}

	/// <summary>
	/// Adjustments or replacements related to floating AtoNs, such as buoys, which are anchored but can move with water currents.
	/// </summary>
	public class floatingAtonChange : S100FC.EnumerationAttribute
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(floatingAtonChange);
		[JsonIgnore]
		public override string S100FC_name => "Floating Aton Change";
		[JsonIgnore]
		public override int sourceIdentifier => floatingAtonChange._sourceIdentifier;
		public const int _sourceIdentifier = 0;
		public floatingAtonChange() {}
		[JsonIgnore]
		public override listedValue[] listedValues => [
				new listedValue("Buoy Adrift", "The buoy is no longer secured to its moorings and is adrift.",1),
				new listedValue("Buoy Damaged", "The buoy has been damaged due to external factors (wind, sea state, collision with a vessel).",2),
				new listedValue("Buoy Daymark Unreliable", "Colour of the buoy daymark is not visible due to damage or fading of colours (out of tolerance with colour recommendations).",3),
				new listedValue("Buoy Destroyed", "The buoy has suffered extensive damage and is not useable.",4),
				new listedValue("Buoy Missing", "No buoy at its advertised/charted position or in the vicinity.",5),
				new listedValue("Buoy Move", "The buoy has been or will be moved intentionally.",6),
				new listedValue("Buoy off Position", "The buoy has been dragged off its advertised position due to wind or current affecting the mooring system.",7),
				new listedValue("Buoy Re-established", "The re-establishment of a buoy which was previously announced either destroyed or temporarily removed.",8),
				new listedValue("Buoy Restored to Normal", "The buoy has been restored to normal condition.",9),
				new listedValue("Buoy Topmark Damaged", "The topmark of the buoy is damaged due to external factors (wind, sea state, collision with a vessel).",10),
				new listedValue("Buoy Topmark Missing", "The topmark of the buoy is missing.",11),
				new listedValue("Buoy Will Be Withdrawn", "The buoy has been scheduled for removal from service for a fixed term.",12),
				new listedValue("Buoy Withdrawn", "The buoy has been removed from service for a fixed term.",13),
				new listedValue("Buoy Decommissioned for Winter", "A buoy which remains in the water over winter but which is declared unreliable (may be impacted by ice movement).",14),
				new listedValue("Lifted for Winter", "An object that has been removed for the Winter season.",15),
				new listedValue("Light Buoy - Light Damaged", "The light on the buoy is damaged due to external factors (wind, sea state, collision with a vessel).",16),
				new listedValue("Light Buoy - Light Not Synchronized", "The light on the buoy is no longer synchronized with another light or group of lights.",17),
				new listedValue("Light Buoy - Light Unlit", "The light on the buoy is extinguished.",18),
				new listedValue("Light Buoy - Light Unreliable", "The operation of the light on the buoy is unreliable due to technical problems.",19),
				new listedValue("Marine Aids to Navigation Unreliable", "The position or status of Marine Aids to Navigation, over an extensive area, is unreliable due to a natural event (freshet, storm surge, flooding).",20),
				new listedValue("Buoy Commissioned for Navigation Season", "A buoy which was in ice over the winter and has been verified undamaged and in advertised position for the navigational season",21),
				new listedValue("Buoy Replaced by Winter Spar", "A buoy which has been removed and it's location is now marked by a winter spar buoy.",22),
				new listedValue("Seasonal Decommissioning Complete", "The completion of the process to remove summer buoys (and possibly replace some with winter spar buoys).",23),
				new listedValue("Seasonal Decommissioning in Progress", "The commencement of the process to remove summer buoys (and possibly replace some with winter spar buoys).",24),
				new listedValue("Seasonal Commissioning Complete", "The completion of the process to place summer buoys (and the removal of any winter spar buoys).",25),
				new listedValue("Seasonal Commissioning in Progress", "The commencement of the process to place summer buoys (and the removal of any winter spar buoys).",26),
			];

		public static implicit operator floatingAtonChange(int? value) => new floatingAtonChange { value = value };
	}

	/// <summary>
	/// Any modification to an AtoN that uses sound signals, such as foghorns or bells, to assist in navigation under low visibility conditions.
	/// </summary>
	public class audibleSignalAtonChange : S100FC.EnumerationAttribute
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(audibleSignalAtonChange);
		[JsonIgnore]
		public override string S100FC_name => "Audible Signal Aton Change";
		[JsonIgnore]
		public override int sourceIdentifier => audibleSignalAtonChange._sourceIdentifier;
		public const int _sourceIdentifier = 0;
		public audibleSignalAtonChange() {}
		[JsonIgnore]
		public override listedValue[] listedValues => [
				new listedValue("Audible Signal Out Of Service", "The audible signal (device activated by e.g. sea state or wind, irrespective of visibility) is inoperative.",1),
				new listedValue("Fog Signal Out Of Service", "The fog signal is inoperative.",2),
				new listedValue("Audible Signal Operating Properly", "The audible signal (device activated by e.g. sea state or wind, irrespective of visibility) is operating as advertised.",3),
				new listedValue("Fog Signal Operating Properly", "The fog signal is operating as advertised.",4),
			];

		public static implicit operator audibleSignalAtonChange(int? value) => new audibleSignalAtonChange { value = value };
	}

	/// <summary>
	/// The earliest date on which an object (for example a buoy) will be present.
	/// </summary>
	public class dateStart : S100FC.S100_TruncatedDateAttribute
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(dateStart);
		[JsonIgnore]
		public override string S100FC_name => "Date Start";
		[JsonIgnore]
		public override int sourceIdentifier => dateStart._sourceIdentifier;
		public const int _sourceIdentifier = 792;

		public static implicit operator dateStart(String? value) => new dateStart { value = value };
	}

	/// <summary>
	/// The latest date on which an object (for example a buoy) will be present.
	/// </summary>
	public class dateEnd : S100FC.S100_TruncatedDateAttribute
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(dateEnd);
		[JsonIgnore]
		public override string S100FC_name => "Date End";
		[JsonIgnore]
		public override int sourceIdentifier => dateEnd._sourceIdentifier;
		public const int _sourceIdentifier = 790;

		public static implicit operator dateEnd(String? value) => new dateEnd { value = value };
	}

	/// <summary>
	/// Updates or modifications to light-emitting AtoNs, including changing light characteristics, intensity, or operational status.
	/// </summary>
	public class lightedAtonChange : S100FC.EnumerationAttribute
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(lightedAtonChange);
		[JsonIgnore]
		public override string S100FC_name => "Lighted Aton Change";
		[JsonIgnore]
		public override int sourceIdentifier => lightedAtonChange._sourceIdentifier;
		public const int _sourceIdentifier = 0;
		public lightedAtonChange() {}
		[JsonIgnore]
		public override listedValue[] listedValues => [
				new listedValue("Light Unlit", "The light is extinguished.",1),
				new listedValue("Light Unreliable", "The light is unreliable due to technical problems.",2),
				new listedValue("Light Re-Establishment", "The re-establishment of a light which was previously announced as either destroyed or temporarily removed.",3),
				new listedValue("Light Range Reduced", "The nominal range of the light is less than the advertised range.",4),
				new listedValue("Light Without Rhythm", "Due to technical problems the light has no more rhythm and is in fixed light mode.",5),
				new listedValue("Light Out Of Synchronization", "The light is no longer synchronized with another light or group of lights.",6),
				new listedValue("Light Daymark Unreliable", "The light daymark is not visible due to damage or fading of colours (out of tolerance with colour recommendations).",7),
				new listedValue("Light Operating Properly", "The light is operating as advertised",8),
				new listedValue("Sector Light - Sector Obscured", "The light sector has been fully or partly obscured.",9),
				new listedValue("Front Light Unlit", "The front leading light is extinguished. / The front range light is extinguished.",10),
				new listedValue("Rear Light Unlit", "The rear leading light is extinguished. / The rear range light is extinguished.",11),
				new listedValue("Front Light Unreliable", "The operation of the front leading light is unreliable due to technical problems. / The operation of the front range light is unreliable due to technical problems.",12),
				new listedValue("Rear Light Unreliable", "The operation of the rear leading light is unreliable due to technical problems. / The operation of the rear range light is unreliable due to technical problems.",13),
				new listedValue("Front Light Range Reduced", "The nominal range of the front leading light is reduced. / The nominal range of the front range light is reduced.",14),
				new listedValue("Rear Light Range Reduced", "The nominal range of the rear leading light is reduced. / The nominal range of the rear range light is reduced.",15),
				new listedValue("Front Light Without Rhythm", "Due to technical problems front leading light has no rhythm and is in fixed light mode. / Due to technical problems front range light has no rhythm and is in fixed light mode.",16),
				new listedValue("Rear Light Without Rhythm", "Due to technical problems, the rear leading light has no rhythm and is in fixed light mode. / Due to technical problems rear range light has no rhythm and is in fixed light mode.",17),
				new listedValue("Front and Rear Lights out of Synchronization", "The synchronization of the leading lights is abnormal / The synchronization of the range lights is abnormal.",18),
				new listedValue("Front Beacon Unreliable", "The front leading beacon is damaged, obscured or missing. / The front range beacon is damaged, obscured or missing.",19),
				new listedValue("Rear Beacon Unreliable", "The rear leading beacon is damaged, obscured or missing. / The rear range beacon is damaged, obscured or missing",20),
				new listedValue("Front Light is Operating Properly", "The front leading light is operating as advertised. / The front range light is operating as advertised.",21),
				new listedValue("Rear Light is Operating Properly", "The rear leading light is operating as advertised. / The rear range light is operating as advertised.",22),
				new listedValue("Front Beacon Restored to Normal", "The front leading beacon has been restored to normal condition. / The front range beacon has been restored to normal condition.",23),
				new listedValue("Rear Beacon Restored to Normal", "The rear leading beacon has been restored to normal condition. / The rear range beacon has been restored to normal condition.",24),
			];

		public static implicit operator lightedAtonChange(int? value) => new lightedAtonChange { value = value };
	}

	/// <summary>
	/// A non-formatted digital text string.
	/// </summary>
	public class text : S100FC.TextAttribute
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(text);
		[JsonIgnore]
		public override string S100FC_name => "Text";
		[JsonIgnore]
		public override int sourceIdentifier => text._sourceIdentifier;
		public const int _sourceIdentifier = 1200;

		public static implicit operator text(String? value) => new text { value = value };
	}

	/// <summary>
	/// Words set at the head of a passage or page to introduce or categorize.
	/// </summary>
	public class headline : S100FC.TextAttribute
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(headline);
		[JsonIgnore]
		public override string S100FC_name => "Headline";
		[JsonIgnore]
		public override int sourceIdentifier => headline._sourceIdentifier;
		public const int _sourceIdentifier = 1161;

		public static implicit operator headline(String? value) => new headline { value = value };
	}

	/// <summary>
	/// The file name of an externally referenced text file.
	/// </summary>
	public class fileReference : S100FC.TextAttribute
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(fileReference);
		[JsonIgnore]
		public override string S100FC_name => "File Reference";
		[JsonIgnore]
		public override int sourceIdentifier => fileReference._sourceIdentifier;
		public const int _sourceIdentifier = 1158;

		public static implicit operator fileReference(String? value) => new fileReference { value = value };
	}

	/// <summary>
	/// Modifications to electronic or digital AtoNs, such as AIS (Automatic Identification System) AtoNs, virtual AtoNs, or remote-controlled systems.
	/// </summary>
	public class electronicAtonChange : S100FC.EnumerationAttribute
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(electronicAtonChange);
		[JsonIgnore]
		public override string S100FC_name => "Electronic Aton Change";
		[JsonIgnore]
		public override int sourceIdentifier => electronicAtonChange._sourceIdentifier;
		public const int _sourceIdentifier = 0;
		public electronicAtonChange() {}
		[JsonIgnore]
		public override listedValue[] listedValues => [
				new listedValue("AIS Transmitter Out Of Service", "The terrestrial AIS transmitter is inoperative due to a technical issue.",1),
				new listedValue("AIS Transmitter Unreliable", "The terrestrial AIS transmitter is unreliable due to a technical issue or maintenance.",2),
				new listedValue("AIS Transmitter Operating Properly", "The terrestrial AIS transmitter is operating as advertised.",3),
				new listedValue("V-AIS Out Of Service", "Virtual AIS aid to navigation is extinguished.",4),
				new listedValue("V-AIS Unreliable", "Virtual AIS aid is unreliable due to a technical issue or maintenance.",5),
				new listedValue("V-AIS Operating Properly", "Virtual AIS aid to navigation is operating as advertised.",6),
				new listedValue("RACON Out Of Service", "The RACON is inoperative.",7),
				new listedValue("RACON Unreliable", "The RACON is unreliable due to a technical issue or maintenance.",8),
				new listedValue("RACON Operating Properly", "The RACON is operating as advertised.",9),
				new listedValue("DGPS Out Of Service", "The DGPS station is inoperative due to a technical issue.",10),
				new listedValue("DGPS Operating Properly", "The DGPS station is operating as advertised.",11),
				new listedValue("DGPS Unreliable", "The DGPS station is unreliable due to a technical issue or maintenance.",12),
				new listedValue("LORAN C - Operating Properly", "The LORAN C station is operating as advertised.",13),
				new listedValue("LORAN C - Unreliable", "The LORAN C station is unreliable due to a technical issue or maintenance.",14),
				new listedValue("LORAN C - Out Of Service", "The LORAN C station is inoperative due to a technical issue.",15),
				new listedValue("ELORAN Operating Properly", "The eLORAN station is operating as advertised.",16),
				new listedValue("ELORAN Unreliable", "The eLORAN station is unreliable due to a technical issue or maintenance.",17),
				new listedValue("ELORAN Out Of Service", "The eLORAN station is inoperative due to a technical issue.",18),
				new listedValue("DGLONASS Operating Properly", "The DGLONASS station is operating as advertised.",19),
				new listedValue("DGLONASS Unreliable", "The DGLONASS station is unreliable due to a technical issue or maintenance.",20),
				new listedValue("DGLONASS Out Of Service", "The DGLONASS station is inoperative due to a technical issue.",21),
				new listedValue("Chayka Operating Properly", "The Chayka station is operating as advertised.",22),
				new listedValue("Chayka Unreliable", "The Chayka station is unreliable due to a technical issue or maintenance.",23),
				new listedValue("Chayka Out Of Service", "The Chayka station is inoperative due to a technical issue.",24),
				new listedValue("E-Chayka Operating Properly", "The e-Chayka station is operating as advertised.",25),
				new listedValue("E-Chayka Unreliable", "The e-Chayka station is unreliable due to a technical issue or maintenance.",26),
				new listedValue("E-Chayka Out Of Service", "The e-Chayka station is inoperative due to a technical issue.",27),
				new listedValue("EGNOS Operating Properly", "The EGNOS station is operating as advertised.",28),
				new listedValue("EGNOS Unreliable", "The EGNOS station is unreliable due to a technical issue or maintenance.",29),
				new listedValue("EGNOS Out Of Service", "The EGNOS station is inoperative due to a technical issue.",30),
			];

		public static implicit operator electronicAtonChange(int? value) => new electronicAtonChange { value = value };
	}

	/// <summary>
	/// A common unique identifier for entities which describe a single real-world feature, and which is used to identify instances of the feature in end-user systems where the feature may be included in multiple data product types.
	/// </summary>
	public class interoperabilityIdentifier : S100FC.UrnAttribute
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(interoperabilityIdentifier);
		[JsonIgnore]
		public override string S100FC_name => "Interoperability Identifier";
		[JsonIgnore]
		public override int sourceIdentifier => interoperabilityIdentifier._sourceIdentifier;
		public const int _sourceIdentifier = 1134;

		public static implicit operator interoperabilityIdentifier(String? value) => new interoperabilityIdentifier { value = value };
	}

	/// <summary>
	/// The method of human communication, either spoken or written, consisting of the use of words in a structured and conventional way.
	/// </summary>
	public class language : S100FC.TextAttribute
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(language);
		[JsonIgnore]
		public override string S100FC_name => "Language";
		[JsonIgnore]
		public override int sourceIdentifier => language._sourceIdentifier;
		public const int _sourceIdentifier = 0;

		public static implicit operator language(String? value) => new language { value = value };
	}

	/// <summary>
	/// The individual name of a feature.
	/// </summary>
	public class name : S100FC.TextAttribute
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(name);
		[JsonIgnore]
		public override string S100FC_name => "Name";
		[JsonIgnore]
		public override int sourceIdentifier => name._sourceIdentifier;
		public const int _sourceIdentifier = 134;

		public static implicit operator name(String? value) => new name { value = value };
	}

	/// <summary>
	/// The minimum scale at which the feature may be used for example for ECDIS presentation.
	/// </summary>
	public class scaleMinimum : S100FC.IntegerAttribute
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(scaleMinimum);
		[JsonIgnore]
		public override string S100FC_name => "Scale Minimum";
		[JsonIgnore]
		public override int sourceIdentifier => scaleMinimum._sourceIdentifier;
		public const int _sourceIdentifier = 1186;

		public static implicit operator scaleMinimum(int? value) => new scaleMinimum { value = value };
	}

	/// <summary>
	/// The publication, document, or reference work from which information comes or is acquired.
	/// </summary>
	public class source : S100FC.TextAttribute
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(source);
		[JsonIgnore]
		public override string S100FC_name => "Source";
		[JsonIgnore]
		public override int sourceIdentifier => source._sourceIdentifier;
		public const int _sourceIdentifier = 1228;

		public static implicit operator source(String? value) => new source { value = value };
	}

	/// <summary>
	/// The file name of an externally referenced picture file.
	/// </summary>
	public class pictorialRepresentation : S100FC.TextAttribute
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(pictorialRepresentation);
		[JsonIgnore]
		public override string S100FC_name => "Pictorial Representation";
		[JsonIgnore]
		public override int sourceIdentifier => pictorialRepresentation._sourceIdentifier;
		public const int _sourceIdentifier = 1181;

		public static implicit operator pictorialRepresentation(String? value) => new pictorialRepresentation { value = value };
	}

	/// <summary>
	/// Identifier from a list of Aids to Navigation publication, such as List of Lights.
	/// </summary>
	public class atoNNumber : S100FC.TextAttribute
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(atoNNumber);
		[JsonIgnore]
		public override string S100FC_name => "AtoN Number";
		[JsonIgnore]
		public override int sourceIdentifier => atoNNumber._sourceIdentifier;
		public const int _sourceIdentifier = 1072;

		public static implicit operator atoNNumber(String? value) => new atoNNumber { value = value };
	}

	/// <summary>
	/// The value considered by the Data Producer to be the maximum (largest) scale at which the data is to be displayed before it can be considered to be “grossly overscaled”.
	/// </summary>
	public class maximumDisplayScale : S100FC.IntegerAttribute
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(maximumDisplayScale);
		[JsonIgnore]
		public override string S100FC_name => "Maximum Display Scale";
		[JsonIgnore]
		public override int sourceIdentifier => maximumDisplayScale._sourceIdentifier;
		public const int _sourceIdentifier = 1237;

		public static implicit operator maximumDisplayScale(int? value) => new maximumDisplayScale { value = value };
	}

	/// <summary>
	/// The smallest intended viewing scale for the data.
	/// </summary>
	public class minimumDisplayScale : S100FC.IntegerAttribute
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(minimumDisplayScale);
		[JsonIgnore]
		public override string S100FC_name => "Minimum Display Scale";
		[JsonIgnore]
		public override int sourceIdentifier => minimumDisplayScale._sourceIdentifier;
		public const int _sourceIdentifier = 1222;

		public static implicit operator minimumDisplayScale(int? value) => new minimumDisplayScale { value = value };
	}

	/// <summary>
	/// Different categories or kinds of modifications that can be made to data, positions, or objects. For example, changes may involve updates to position, orientation, or attributes of an object.
	/// </summary>
	public class changeTypes : S100FC.EnumerationAttribute
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(changeTypes);
		[JsonIgnore]
		public override string S100FC_name => "Change Types";
		[JsonIgnore]
		public override int sourceIdentifier => changeTypes._sourceIdentifier;
		public const int _sourceIdentifier = 0;
		public changeTypes() {}
		[JsonIgnore]
		public override listedValue[] listedValues => [
				new listedValue("Advance Notice of Change", "Advance notice of a change to an established Aid to Navigation or establishment of a new Aid to Navigation.",1),
				new listedValue("Discrepancy", "(1) A difference between results of duplicate or comparable measures of a quantity.  (2) The difference in computed values of a quantity obtained by different processes using data from the same survey.",2),
				new listedValue("Proposed Change", "Proposed change to an established Aid to Navigation or the establishment of a new Aid to Navigation.",3),
				new listedValue("Temporary Change", "Temporary change to established or newly established Aid to Navigation to mark a hazard, etc.",4),
				new listedValue("Permanent Change", "A permanent change to an established Aid to Navigation or establishment of a new Aid to Navigation.",5),
			];

		public static implicit operator changeTypes(int? value) => new changeTypes { value = value };
	}

}

namespace S100FC.S125.ComplexAttributes
{
	using S100FC.S125.SimpleAttributes;

	/// <summary>
	/// Reference to an object or feature that is external to the dataset.
	/// </summary>
	public class featureReference : S100FC.ComplexAttribute
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(featureReference);
		[JsonIgnore]
		public override string S100FC_name => "Feature Reference";
		[JsonIgnore]
		public override int sourceIdentifier => featureReference._sourceIdentifier;
		public const int _sourceIdentifier = 0;

		#region Attributes
		[JsonIgnore]
		public String?[] interoperabilityIdentifier {
			set { base.SetAttribute("interoperabilityIdentifier", [.. value.Select(e=> new interoperabilityIdentifier { value = e })]); }
			get { return base.GetAttributeValues<interoperabilityIdentifier>(nameof(interoperabilityIdentifier)).Select(e=>e.value).ToArray(); }
		}
		#endregion

		#region Catalogue
		[JsonIgnore]
		public override attributeBindingDefinition[] attributeBindingsCatalogue => [
				new attributeBindingDefinition {
					attribute = nameof(interoperabilityIdentifier),
					lower = 0,
					upper = 2147483647,
					order = 0,
					CreateInstance = () => new interoperabilityIdentifier(),
				},
			];

		#endregion
	}

	/// <summary>
	/// Specific information or description regarding modifications or updates made to an object, system, or dataset. This term typically includes the nature, scope, and reason for the change, as well as any impact it may have on operations or functionality
	/// </summary>
	public class changeDetails : S100FC.ComplexAttribute
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(changeDetails);
		[JsonIgnore]
		public override string S100FC_name => "Change Details";
		[JsonIgnore]
		public override int sourceIdentifier => changeDetails._sourceIdentifier;
		public const int _sourceIdentifier = 0;

		#region Attributes
		[JsonIgnore]
		public int? atonCommissioning {
			set { base.SetAttribute(new atonCommissioning { value = value }); }
			get { return base.GetAttributeValue<atonCommissioning>(nameof(atonCommissioning))?.value; }
		}
		[JsonIgnore]
		public int? atonRemoval {
			set { base.SetAttribute(new atonRemoval { value = value }); }
			get { return base.GetAttributeValue<atonRemoval>(nameof(atonRemoval))?.value; }
		}
		[JsonIgnore]
		public int? atonReplacement {
			set { base.SetAttribute(new atonReplacement { value = value }); }
			get { return base.GetAttributeValue<atonReplacement>(nameof(atonReplacement))?.value; }
		}
		[JsonIgnore]
		public int? fixedAtonChange {
			set { base.SetAttribute(new fixedAtonChange { value = value }); }
			get { return base.GetAttributeValue<fixedAtonChange>(nameof(fixedAtonChange))?.value; }
		}
		[JsonIgnore]
		public int? floatingAtonChange {
			set { base.SetAttribute(new floatingAtonChange { value = value }); }
			get { return base.GetAttributeValue<floatingAtonChange>(nameof(floatingAtonChange))?.value; }
		}
		[JsonIgnore]
		public int? audibleSignalAtonChange {
			set { base.SetAttribute(new audibleSignalAtonChange { value = value }); }
			get { return base.GetAttributeValue<audibleSignalAtonChange>(nameof(audibleSignalAtonChange))?.value; }
		}
		[JsonIgnore]
		public int? lightedAtonChange {
			set { base.SetAttribute(new lightedAtonChange { value = value }); }
			get { return base.GetAttributeValue<lightedAtonChange>(nameof(lightedAtonChange))?.value; }
		}
		[JsonIgnore]
		public int? electronicAtonChange {
			set { base.SetAttribute(new electronicAtonChange { value = value }); }
			get { return base.GetAttributeValue<electronicAtonChange>(nameof(electronicAtonChange))?.value; }
		}
		#endregion

		#region Catalogue
		[JsonIgnore]
		public override attributeBindingDefinition[] attributeBindingsCatalogue => [
				new attributeBindingDefinition {
					attribute = nameof(atonCommissioning),
					lower = 0,
					upper = 1,
					order = 0,
					permitedValues = [1,2,3,4,5,6,7,8,9,10,11,12,13],
					CreateInstance = () => new atonCommissioning(),
				},
				new attributeBindingDefinition {
					attribute = nameof(atonRemoval),
					lower = 0,
					upper = 1,
					order = 1,
					permitedValues = [1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,24,25,26,27],
					CreateInstance = () => new atonRemoval(),
				},
				new attributeBindingDefinition {
					attribute = nameof(atonReplacement),
					lower = 0,
					upper = 1,
					order = 2,
					permitedValues = [1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16],
					CreateInstance = () => new atonReplacement(),
				},
				new attributeBindingDefinition {
					attribute = nameof(fixedAtonChange),
					lower = 0,
					upper = 1,
					order = 3,
					permitedValues = [1,2,3,4,5,6,7,8,9,10,11],
					CreateInstance = () => new fixedAtonChange(),
				},
				new attributeBindingDefinition {
					attribute = nameof(floatingAtonChange),
					lower = 0,
					upper = 1,
					order = 4,
					permitedValues = [1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24,25,26],
					CreateInstance = () => new floatingAtonChange(),
				},
				new attributeBindingDefinition {
					attribute = nameof(audibleSignalAtonChange),
					lower = 0,
					upper = 1,
					order = 5,
					permitedValues = [1,2,3,4],
					CreateInstance = () => new audibleSignalAtonChange(),
				},
				new attributeBindingDefinition {
					attribute = nameof(lightedAtonChange),
					lower = 0,
					upper = 1,
					order = 6,
					permitedValues = [1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24],
					CreateInstance = () => new lightedAtonChange(),
				},
				new attributeBindingDefinition {
					attribute = nameof(electronicAtonChange),
					lower = 0,
					upper = 1,
					order = 7,
					permitedValues = [1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24,25,26,27,28,29,30],
					CreateInstance = () => new electronicAtonChange(),
				},
			];

		#endregion
	}

	/// <summary>
	/// Provides the name of an entity, defines the national language of the name, and provides the option to display the name at various system display settings.
	/// </summary>
	public class featureName : S100FC.ComplexAttribute
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(featureName);
		[JsonIgnore]
		public override string S100FC_name => "Feature Name";
		[JsonIgnore]
		public override int sourceIdentifier => featureName._sourceIdentifier;
		public const int _sourceIdentifier = 1253;

		#region Attributes
		[JsonIgnore]
		public String? language {
			set { base.SetAttribute(new language { value = value }); }
			get { return base.GetAttributeValue<language>(nameof(language))?.value; }
		}
		[JsonIgnore]
		public String? name {
			set { base.SetAttribute(new name { value = value }); }
			get { return base.GetAttributeValue<name>(nameof(name))?.value; }
		}
		#endregion

		#region Catalogue
		[JsonIgnore]
		public override attributeBindingDefinition[] attributeBindingsCatalogue => [
				new attributeBindingDefinition {
					attribute = nameof(language),
					lower = 1,
					upper = 1,
					order = 0,
					CreateInstance = () => new language(),
				},
				new attributeBindingDefinition {
					attribute = nameof(name),
					lower = 1,
					upper = 1,
					order = 1,
					CreateInstance = () => new name(),
				},
			];

		#endregion
	}

	/// <summary>
	/// A period in time during which a service, system or device is expected to not be operational.
	/// </summary>
	public class expectedOutage : S100FC.ComplexAttribute
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(expectedOutage);
		[JsonIgnore]
		public override string S100FC_name => "Expected Outage";
		[JsonIgnore]
		public override int sourceIdentifier => expectedOutage._sourceIdentifier;
		public const int _sourceIdentifier = 1241;

		#region Attributes
		[JsonIgnore]
		public String? dateEnd {
			set { base.SetAttribute(new dateEnd { value = value }); }
			get { return base.GetAttributeValue<dateEnd>(nameof(dateEnd))?.value; }
		}
		[JsonIgnore]
		public String? dateStart {
			set { base.SetAttribute(new dateStart { value = value }); }
			get { return base.GetAttributeValue<dateStart>(nameof(dateStart))?.value; }
		}
		#endregion

		#region Catalogue
		[JsonIgnore]
		public override attributeBindingDefinition[] attributeBindingsCatalogue => [
				new attributeBindingDefinition {
					attribute = nameof(dateEnd),
					lower = 0,
					upper = 1,
					order = 0,
					CreateInstance = () => new dateEnd(),
				},
				new attributeBindingDefinition {
					attribute = nameof(dateStart),
					lower = 1,
					upper = 1,
					order = 1,
					CreateInstance = () => new dateStart(),
				},
			];

		#endregion
	}

	/// <summary>
	/// Textual information about the feature. The information may be provided as a string of text or as a file name of a single external text file that contains the text.
	/// </summary>
	public class information : S100FC.ComplexAttribute
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(information);
		[JsonIgnore]
		public override string S100FC_name => "Information";
		[JsonIgnore]
		public override int sourceIdentifier => information._sourceIdentifier;
		public const int _sourceIdentifier = 1130;

		#region Attributes
		[JsonIgnore]
		public String? fileLocator {
			set { base.SetAttribute(new fileLocator { value = value }); }
			get { return base.GetAttributeValue<fileLocator>(nameof(fileLocator))?.value; }
		}
		[JsonIgnore]
		public String? fileReference {
			set { base.SetAttribute(new fileReference { value = value }); }
			get { return base.GetAttributeValue<fileReference>(nameof(fileReference))?.value; }
		}
		[JsonIgnore]
		public String? headline {
			set { base.SetAttribute(new headline { value = value }); }
			get { return base.GetAttributeValue<headline>(nameof(headline))?.value; }
		}
		[JsonIgnore]
		public String? language {
			set { base.SetAttribute(new language { value = value }); }
			get { return base.GetAttributeValue<language>(nameof(language))?.value; }
		}
		[JsonIgnore]
		public String? text {
			set { base.SetAttribute(new text { value = value }); }
			get { return base.GetAttributeValue<text>(nameof(text))?.value; }
		}
		#endregion

		#region Catalogue
		[JsonIgnore]
		public override attributeBindingDefinition[] attributeBindingsCatalogue => [
				new attributeBindingDefinition {
					attribute = nameof(fileLocator),
					lower = 0,
					upper = 1,
					order = 0,
					CreateInstance = () => new fileLocator(),
				},
				new attributeBindingDefinition {
					attribute = nameof(fileReference),
					lower = 0,
					upper = 1,
					order = 1,
					CreateInstance = () => new fileReference(),
				},
				new attributeBindingDefinition {
					attribute = nameof(headline),
					lower = 0,
					upper = 1,
					order = 2,
					CreateInstance = () => new headline(),
				},
				new attributeBindingDefinition {
					attribute = nameof(language),
					lower = 1,
					upper = 1,
					order = 3,
					CreateInstance = () => new language(),
				},
				new attributeBindingDefinition {
					attribute = nameof(text),
					lower = 0,
					upper = 1,
					order = 4,
					CreateInstance = () => new text(),
				},
			];

		#endregion
	}

}

namespace S100FC.S125.InformationAssociation
{
	using S100FC.S125.SimpleAttributes;
	using S100FC.S125.ComplexAttributes;

	/// <summary>
	/// 
	/// </summary>
	public class AtonStatus : S100FC.association
	{
		public static string role => "atonPart";
		public AtonStatus() {
			base.S100FC_code = nameof(AtonStatus);
			base.S100FC_name = "Aton status";
		}

		#region Catalogue
		#endregion
	}

}

namespace S100FC.S125.FeatureAssociation
{
	using S100FC.S125.SimpleAttributes;
	using S100FC.S125.ComplexAttributes;

	/// <summary>
	/// Two or more features in the same horizontal direction, particularly those features so placed as navigational aids to mark any line of importance to vessels, as a channel. The one nearest the observer is the front mark and the one farthest from the observer is the rear mark.
	/// </summary>
	public class RangeSystem : S100FC.association
	{
		public static string[] roles => ["navigableTrack","navigationLine"];
		public RangeSystem() {
			base.S100FC_code = nameof(RangeSystem);
			base.S100FC_name = "Range System";
		}

		#region Catalogue
		#endregion
	}

	/// <summary>
	/// 
	/// </summary>
	public class AtonAggregations : S100FC.association
	{
		public static string[] roles => ["peerAtonAggregation","atonAggregationBy"];
		public AtonAggregations() {
			base.S100FC_code = nameof(AtonAggregations);
			base.S100FC_name = "Aton aggregations";
		}

		#region Catalogue
		#endregion
	}

	/// <summary>
	/// 
	/// </summary>
	public class AtonAssociations : S100FC.association
	{
		public static string[] roles => ["peerAtonAssociation","atonAssociationBy"];
		public AtonAssociations() {
			base.S100FC_code = nameof(AtonAssociations);
			base.S100FC_name = "Aton associations";
		}

		#region Catalogue
		#endregion
	}

	/// <summary>
	/// 
	/// </summary>
	public class DangerousFeatureAssociation : S100FC.association
	{
		public static string[] roles => ["danger","markingAton"];
		public DangerousFeatureAssociation() {
			base.S100FC_code = nameof(DangerousFeatureAssociation);
			base.S100FC_name = "Dangerous feature association";
		}

		#region Catalogue
		#endregion
	}

	/// <summary>
	/// A feature association for the binding between a navigation aid or other associated equipment feature and the structure that supports it. The structure itself may or may not be intended as an aid to navigation.
	/// </summary>
	public class StructureEquipment : S100FC.association
	{
		public static string[] roles => ["parent","child"];
		public StructureEquipment() {
			base.S100FC_code = nameof(StructureEquipment);
			base.S100FC_name = "Structure/Equipment";
		}

		#region Catalogue
		#endregion
	}

	/// <summary>
	/// 
	/// </summary>
	public class PhysicalAIS : S100FC.association
	{
		public static string[] roles => ["physicalAISBroadcastBy","physicalAISBroadcasts"];
		public PhysicalAIS() {
			base.S100FC_code = nameof(PhysicalAIS);
			base.S100FC_name = "Physical AIS";
		}

		#region Catalogue
		#endregion
	}

	/// <summary>
	/// 
	/// </summary>
	public class SyntheticAIS : S100FC.association
	{
		public static string[] roles => ["syntheticAISBroadcastBy","syntheticAISBroadcasts"];
		public SyntheticAIS() {
			base.S100FC_code = nameof(SyntheticAIS);
			base.S100FC_name = "Synthetic AIS";
		}

		#region Catalogue
		#endregion
	}

	/// <summary>
	/// 
	/// </summary>
	public class VirtualAIS : S100FC.association
	{
		public static string[] roles => ["virtualAISBroadcastBy","virtualAISBroadcasts"];
		public VirtualAIS() {
			base.S100FC_code = nameof(VirtualAIS);
			base.S100FC_name = "Virtual AIS";
		}

		#region Catalogue
		#endregion
	}

}

namespace S100FC.S125.InformationTypes
{
	using S100FC.S125.SimpleAttributes;
	using S100FC.S125.ComplexAttributes;

	/// <summary>
	/// This refers to the current operational status or condition of an Aid to Navigation (AtoN). It provides details about whether the navigational aid (such as a buoy, light, or beacon) is functioning properly, temporarily out of service, under maintenance, or has any other status that affects its operation or visibility to mariners
	/// </summary>
	public class AtonStatusInformation : S100FC.InformationType, IInformationBindings
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(AtonStatusInformation);
		[JsonIgnore]
		public override string S100FC_name => "Aton Status Information";
		[JsonIgnore]
		public override int sourceIdentifier => AtonStatusInformation._sourceIdentifier;
		public const int _sourceIdentifier = 0;

		#region Attributes
		[JsonIgnore]
		public changeDetails? changeDetails {
			set { base.SetAttribute(value); }
			get { return base.GetAttributeValue<changeDetails>(nameof(changeDetails)); }
		}
		[JsonIgnore]
		public int? changeTypes {
			set { base.SetAttribute(new changeTypes { value = value }); }
			get { return base.GetAttributeValue<changeTypes>(nameof(changeTypes))?.value; }
		}
		#endregion

		#region Catalogue
		[JsonIgnore]
		public override attributeBindingDefinition[] attributeBindingsCatalogue => [
				new attributeBindingDefinition {
					attribute = nameof(changeDetails),
					lower = 1,
					upper = 1,
					order = 0,
					CreateInstance = () => new changeDetails(),
				},
				new attributeBindingDefinition {
					attribute = nameof(changeTypes),
					lower = 0,
					upper = 1,
					order = 1,
					permitedValues = [1,2,3,4,5],
					CreateInstance = () => new changeTypes(),
				},
			];

		public override informationBindingDefinition[] GetInformationBindingsDefinitions() => AtonStatusInformation.informationBindingsDefinitions;

		public static informationBindingDefinition[] informationBindingsDefinitions => [
			];

		#endregion
	}

}

namespace S100FC.S125.FeatureTypes
{
	using S100FC.S125.SimpleAttributes;
	using S100FC.S125.ComplexAttributes;
	using S100FC.S125.InformationTypes;

	/// <summary>
	/// A geographical area that describes the coverage and extent of spatial objects.
	/// </summary>
	public class DataCoverage : S100FC.FeatureType, IInformationBindings, IFeatureBindings
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(DataCoverage);
		[JsonIgnore]
		public override string S100FC_name => "Data Coverage";
		[JsonIgnore]
		public override int sourceIdentifier => DataCoverage._sourceIdentifier;
		public const int _sourceIdentifier = 661;

		#region Attributes
		[JsonIgnore]
		public int? maximumDisplayScale {
			set { base.SetAttribute(new maximumDisplayScale { value = value }); }
			get { return base.GetAttributeValue<maximumDisplayScale>(nameof(maximumDisplayScale))?.value; }
		}
		[JsonIgnore]
		public int? minimumDisplayScale {
			set { base.SetAttribute(new minimumDisplayScale { value = value }); }
			get { return base.GetAttributeValue<minimumDisplayScale>(nameof(minimumDisplayScale))?.value; }
		}
		#endregion

		#region Catalogue
		[JsonIgnore]
		public override attributeBindingDefinition[] attributeBindingsCatalogue => [
				new attributeBindingDefinition {
					attribute = nameof(maximumDisplayScale),
					lower = 1,
					upper = 1,
					order = 0,
					CreateInstance = () => new maximumDisplayScale(),
				},
				new attributeBindingDefinition {
					attribute = nameof(minimumDisplayScale),
					lower = 1,
					upper = 1,
					order = 1,
					CreateInstance = () => new minimumDisplayScale(),
				},
			];

		public override informationBindingDefinition[] GetInformationBindingsDefinitions() => DataCoverage.informationBindingsDefinitions;

		public static informationBindingDefinition[] informationBindingsDefinitions => [
			];

		public override featureBindingDefinition[] GetFeatureBindingsDefinitions() => DataCoverage.featureBindingsDefinitions;

		public static featureBindingDefinition[] featureBindingsDefinitions => [
			];

		#endregion

		[JsonIgnore]
		public override Primitives[] permittedPrimitives => [Primitives.surface];
	}

	/// <summary>
	/// A  generic feature used to position and portray Aton Status Information.
	/// </summary>
	public class AtonStatusIndication : S100FC.FeatureType, IInformationBindings, IFeatureBindings
	{
		[JsonIgnore]
		public override string S100FC_code => nameof(AtonStatusIndication);
		[JsonIgnore]
		public override string S100FC_name => "Aton Status Indication";
		[JsonIgnore]
		public override int sourceIdentifier => AtonStatusIndication._sourceIdentifier;
		public const int _sourceIdentifier = 0;

		#region Attributes
		[JsonIgnore]
		public expectedOutage? expectedOutage {
			set { base.SetAttribute(value); }
			get { return base.GetAttributeValue<expectedOutage>(nameof(expectedOutage)); }
		}
		[JsonIgnore]
		public featureReference?[] featureReference {
			set { base.SetAttribute("featureReference", value); }
			get { return base.GetAttributeValues<featureReference>(nameof(featureReference)); }
		}
		[JsonIgnore]
		public information?[] information {
			set { base.SetAttribute("information", value); }
			get { return base.GetAttributeValues<information>(nameof(information)); }
		}
		[JsonIgnore]
		public int? scaleMinimum {
			set { base.SetAttribute(new scaleMinimum { value = value }); }
			get { return base.GetAttributeValue<scaleMinimum>(nameof(scaleMinimum))?.value; }
		}
		[JsonIgnore]
		public featureName?[] featureName {
			set { base.SetAttribute("featureName", value); }
			get { return base.GetAttributeValues<featureName>(nameof(featureName)); }
		}
		[JsonIgnore]
		public changeDetails? changeDetails {
			set { base.SetAttribute(value); }
			get { return base.GetAttributeValue<changeDetails>(nameof(changeDetails)); }
		}
		[JsonIgnore]
		public int? changeTypes {
			set { base.SetAttribute(new changeTypes { value = value }); }
			get { return base.GetAttributeValue<changeTypes>(nameof(changeTypes))?.value; }
		}
		#endregion

		#region Catalogue
		[JsonIgnore]
		public override attributeBindingDefinition[] attributeBindingsCatalogue => [
				new attributeBindingDefinition {
					attribute = nameof(expectedOutage),
					lower = 0,
					upper = 1,
					order = 0,
					CreateInstance = () => new expectedOutage(),
				},
				new attributeBindingDefinition {
					attribute = nameof(featureReference),
					lower = 0,
					upper = 2147483647,
					order = 1,
					CreateInstance = () => new featureReference(),
				},
				new attributeBindingDefinition {
					attribute = nameof(information),
					lower = 0,
					upper = 2147483647,
					order = 2,
					CreateInstance = () => new information(),
				},
				new attributeBindingDefinition {
					attribute = nameof(scaleMinimum),
					lower = 0,
					upper = 1,
					order = 3,
					CreateInstance = () => new scaleMinimum(),
				},
				new attributeBindingDefinition {
					attribute = nameof(featureName),
					lower = 0,
					upper = 2147483647,
					order = 4,
					CreateInstance = () => new featureName(),
				},
				new attributeBindingDefinition {
					attribute = nameof(changeDetails),
					lower = 0,
					upper = 1,
					order = 5,
					CreateInstance = () => new changeDetails(),
				},
				new attributeBindingDefinition {
					attribute = nameof(changeTypes),
					lower = 0,
					upper = 1,
					order = 6,
					permitedValues = [1,2,3,4,5],
					CreateInstance = () => new changeTypes(),
				},
			];

		public override informationBindingDefinition[] GetInformationBindingsDefinitions() => AtonStatusIndication.informationBindingsDefinitions;

		public static informationBindingDefinition[] informationBindingsDefinitions => [
				new informationBindingDefinition {
					roleType = "association",
					role = "statusPart",
					association = "AtonStatus",
					lower = 0,
					upper = 1,
					informationTypes = [nameof(AtonStatusInformation)],
					CreateInstance = () => new informationBinding<InformationAssociation.AtonStatus>() {
						roleType = "association",
						role = "statusPart",
					},
				},
			];

		public static informationBinding<InformationAssociation.AtonStatus> AtonStatus => new informationBinding<InformationAssociation.AtonStatus> {
			roleType = "association",
			role = "statusPart",
			informationType = "AtonStatusIndication",
		};

		public override featureBindingDefinition[] GetFeatureBindingsDefinitions() => AtonStatusIndication.featureBindingsDefinitions;

		public static featureBindingDefinition[] featureBindingsDefinitions => [
			];

		#endregion

		[JsonIgnore]
		public override Primitives[] permittedPrimitives => [Primitives.point];
	}

}

namespace S100FC.S125
{
	using System.Text.Json;
	using S100FC.S125.SimpleAttributes;
	using S100FC.S125.ComplexAttributes;
	using S100FC.S125.InformationAssociation;
	using S100FC.S125.FeatureAssociation;
	using S100FC.S125.InformationTypes;
	using S100FC.S125.FeatureTypes;

	public class Summary : ISummary
	{
		public static string Name => "Marine Aids to Navigation (AtoN)";
		public static string Scope => "Ocean, Coastal, Ports and Harbors. Excludes Inland waters.";
		public static string ProductId => "S-125";
		public static Version Version => new Version("1.0.0");
		public static DateOnly VersionDate => DateOnly.ParseExact("2026-03-03", "yyyy-MM-dd");
		public static string[] ComplexTypes => ["featureReference","changeDetails","featureName","expectedOutage","information"];
		public static string[] InformationAssociationTypes => ["AtonStatus"];
		public static string[] FeatureAssociationTypes => ["RangeSystem","AtonAggregations","AtonAssociations","DangerousFeatureAssociation","StructureEquipment","PhysicalAIS","SyntheticAIS","VirtualAIS"];
		public static string[] InformationTypes => ["AtonStatusInformation"];
		public static string[] FeatureTypes => ["DataCoverage","AtonStatusIndication"];
		public static string[] PrimitiveFeatures(Primitives primitive) => primitive switch {
			Primitives.noGeometry => [],
			Primitives.point => ["AtonStatusIndication"],
			Primitives.pointSet => [],
			Primitives.curve => [],
			Primitives.surface => ["DataCoverage"],
			_ => throw new InvalidOperationException(),
		};
		public static definitionReference[] definitionReferenceInformationTypes => [
		];
		public static definitionReference[] definitionReferenceFeatureTypes => [
			new definitionReference(661, "IHOREG", "DataCoverage", "Data Coverage", [Primitives.surface], typeof(DataCoverage)),
		];
	}

	public static class Extensions {
		public static informationBinding CreateInformationBinding(string informationType, string association) => $"{informationType}::{association}" switch {
			"AtonStatusIndication::AtonStatus" => AtonStatusIndication.AtonStatus,
			"" => throw new KeyNotFoundException(),
			_ => throw new KeyNotFoundException(),
		};

		public static featureBinding CreateFeatureBinding(string featureType, string association, string role) => $"{featureType}::{association}" switch {
			"" => throw new KeyNotFoundException(),
			_ => throw new KeyNotFoundException(),
		};

		public static JsonSerializerOptions AppendTypeInfoResolver(this JsonSerializerOptions jsonSerializerOptions) {
			var resolver = new System.Text.Json.Serialization.Metadata.DefaultJsonTypeInfoResolver();
			resolver.Modifiers.Add(typeInfo => {
				/*
				if (typeInfo.Type == typeof(S100FC.informationBinding)) {
					typeInfo.PolymorphismOptions = new System.Text.Json.Serialization.Metadata.JsonPolymorphismOptions {
						TypeDiscriminatorPropertyName = "code",
						IgnoreUnrecognizedTypeDiscriminators = true,
					};
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(informationBinding<InformationAssociation.AtonStatus>), typeDiscriminator: "AtonStatus"));
				}
				if (typeInfo.Type == typeof(S100FC.featureBinding)) {
					typeInfo.PolymorphismOptions = new System.Text.Json.Serialization.Metadata.JsonPolymorphismOptions {
						TypeDiscriminatorPropertyName = "code",
						IgnoreUnrecognizedTypeDiscriminators = true,
					};
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(featureBinding<FeatureAssociation.RangeSystem>), typeDiscriminator: "RangeSystem"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(featureBinding<FeatureAssociation.AtonAggregations>), typeDiscriminator: "AtonAggregations"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(featureBinding<FeatureAssociation.AtonAssociations>), typeDiscriminator: "AtonAssociations"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(featureBinding<FeatureAssociation.DangerousFeatureAssociation>), typeDiscriminator: "DangerousFeatureAssociation"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(featureBinding<FeatureAssociation.StructureEquipment>), typeDiscriminator: "StructureEquipment"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(featureBinding<FeatureAssociation.PhysicalAIS>), typeDiscriminator: "PhysicalAIS"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(featureBinding<FeatureAssociation.SyntheticAIS>), typeDiscriminator: "SyntheticAIS"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(featureBinding<FeatureAssociation.VirtualAIS>), typeDiscriminator: "VirtualAIS"));
				}
				*/
				if (typeInfo.Type == typeof(S100FC.attributeBinding)) {
					typeInfo.PolymorphismOptions = new System.Text.Json.Serialization.Metadata.JsonPolymorphismOptions {
						TypeDiscriminatorPropertyName = "code",
						IgnoreUnrecognizedTypeDiscriminators = true,
					};
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(fileLocator), typeDiscriminator: "fileLocator"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(atonCommissioning), typeDiscriminator: "atonCommissioning"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(atonRemoval), typeDiscriminator: "atonRemoval"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(atonReplacement), typeDiscriminator: "atonReplacement"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(fixedAtonChange), typeDiscriminator: "fixedAtonChange"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(floatingAtonChange), typeDiscriminator: "floatingAtonChange"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(audibleSignalAtonChange), typeDiscriminator: "audibleSignalAtonChange"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(dateStart), typeDiscriminator: "dateStart"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(dateEnd), typeDiscriminator: "dateEnd"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(lightedAtonChange), typeDiscriminator: "lightedAtonChange"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(text), typeDiscriminator: "text"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(headline), typeDiscriminator: "headline"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(fileReference), typeDiscriminator: "fileReference"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(electronicAtonChange), typeDiscriminator: "electronicAtonChange"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(interoperabilityIdentifier), typeDiscriminator: "interoperabilityIdentifier"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(language), typeDiscriminator: "language"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(name), typeDiscriminator: "name"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(scaleMinimum), typeDiscriminator: "scaleMinimum"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(source), typeDiscriminator: "source"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(pictorialRepresentation), typeDiscriminator: "pictorialRepresentation"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(atoNNumber), typeDiscriminator: "atoNNumber"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(maximumDisplayScale), typeDiscriminator: "maximumDisplayScale"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(minimumDisplayScale), typeDiscriminator: "minimumDisplayScale"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(changeTypes), typeDiscriminator: "changeTypes"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(featureReference), typeDiscriminator: "featureReference"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(changeDetails), typeDiscriminator: "changeDetails"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(featureName), typeDiscriminator: "featureName"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(expectedOutage), typeDiscriminator: "expectedOutage"));
					typeInfo.PolymorphismOptions.DerivedTypes.Add(new System.Text.Json.Serialization.Metadata.JsonDerivedType(typeof(information), typeDiscriminator: "information"));
				}
			});
			jsonSerializerOptions.TypeInfoResolver = resolver;
			return jsonSerializerOptions;
		}
	}
}
