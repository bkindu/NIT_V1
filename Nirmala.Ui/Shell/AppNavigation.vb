Imports System.Collections.Generic
Imports System.Windows.Forms

''' <summary>One menu row shared by the Detailed Horoscope list and the CHOICE list.</summary>
Public NotInheritable Class AppMenus
    Private Sub New()
    End Sub

    Public Const HomeKey As String = "home"
    Public Const DetailedKey As String = "detailed"
    Public Const MediumKey As String = "medium"
    Public Const KundliKey As String = "kundli"
    Public Const VarshKey As String = "varsh"
    Public Const MatchKey As String = "match"
    Public Const PrashanKey As String = "prashan"
    Public Const MuhuratKey As String = "muhurat"
    Public Const PanchangKey As String = "panchang"
    Public Const NumerologyKey As String = "numerology"
    Public Const PalmistryKey As String = "palmistry"
    Public Const ResearchKey As String = "research"
    Public Const LalKey As String = "lal"
    Public Const BioKey As String = "bio"
    Public Const GraphKey As String = "graph"
    Public Const SearchKey As String = "search"

    ''' <summary>Side menu and top module row: Home, then the 15 modules.</summary>
    Public Shared Function TopOrder() As IReadOnlyList(Of SideItem)
        Return New SideItem() {
            Item(HomeKey, "Home", Glyph.Home, True),
            Item(DetailedKey, "Detailed Horoscope", Glyph.Star, True),
            Item(MediumKey, "Medium Horoscope", Glyph.Document, True),
            Item(KundliKey, "Kundli", Glyph.Star, True),
            Item(VarshKey, "Varsh Phal", Glyph.Calendar, True),
            Item(MatchKey, "Match Making", Glyph.People, True),
            Item(PrashanKey, "Prashan Kundli", Glyph.Info, True),
            Item(MuhuratKey, "Muhurat", Glyph.CalendarDay, True),
            Item(PanchangKey, "Panchang", Glyph.Calendar, True),
            Item(NumerologyKey, "Numerology", Glyph.List, True),
            Item(PalmistryKey, "Palmistry", Glyph.Contact, True),
            Item(ResearchKey, "Research", Glyph.Search, True),
            Item(LalKey, "Lal Kitab", Glyph.Document, True),
            Item(BioKey, "Bio-Rhythms", Glyph.Health, True),
            Item(GraphKey, "Graphology", Glyph.Edit, True),
            Item(SearchKey, "Search Record", Glyph.Search, True)
        }
    End Function

    ''' <summary>Left rail. Same list as the top strip, in the same order.</summary>
    Public Shared Function EntryRail() As IReadOnlyList(Of SideItem)
        Return TopOrder()
    End Function

    ''' <summary>Side menu on every screen. Same list as the top strip.</summary>
    Public Shared Function DetailedOrder() As IReadOnlyList(Of SideItem)
        Return TopOrder()
    End Function

    ''' <summary>CHOICE menu on the Birth Details screen.</summary>
    Public Shared Function ChoiceOrder() As IReadOnlyList(Of SideItem)
        Return New SideItem() {
            Item(DetailedKey, "Detailed Horoscope", Glyph.Contact, True),
            Item(MediumKey, "Medium Horoscope", Glyph.Document, True),
            Item(NumerologyKey, "Numerology", Glyph.Document, True),
            Item(PalmistryKey, "Palmistry", Glyph.Contact, True),
            Item(ResearchKey, "Research", Glyph.Search, True),
            Item(VarshKey, "Varsh Phal", Glyph.Calendar, True),
            Item(MatchKey, "Match Making", Glyph.Contact, True),
            Item(LalKey, "Lal Kitab", Glyph.Document, True),
            Item(BioKey, "Bio-Rhythms", Glyph.Health, True),
            Item(GraphKey, "Graphology", Glyph.Edit, True),
            Item(PrashanKey, "Prashan Kundli", Glyph.Info, True),
            Item(MuhuratKey, "Muhurat", Glyph.CalendarDay, True),
            Item(SearchKey, "Search Record", Glyph.Search, True)
        }
    End Function

    ''' <summary>Menu shown beside the Match Making screen.</summary>
    Public Shared Function MatchOrder() As IReadOnlyList(Of SideItem)
        Return New SideItem() {
            Item(DetailedKey, "Detailed Horoscope", Glyph.Contact, True),
            Item(MediumKey, "Medium Horoscope", Glyph.Document, True),
            Item(KundliKey, "Kundli", Glyph.Star, True),
            Item(VarshKey, "Varsh Phal", Glyph.Calendar, True),
            Item(MatchKey, "Match Making", Glyph.Contact, True),
            Item(PrashanKey, "Prashan Kundli", Glyph.Info, True),
            Item(MuhuratKey, "Muhurat", Glyph.CalendarDay, True),
            Item(SearchKey, "Search Record", Glyph.Search, True),
            Item(NumerologyKey, "Numerology", Glyph.Document, True),
            Item(PalmistryKey, "Palmistry", Glyph.Contact, True),
            Item(ResearchKey, "Research", Glyph.Search, True),
            Item(LalKey, "Lal Kitab", Glyph.Document, True),
            Item(BioKey, "Bio-Rhythms", Glyph.Health, True),
            Item(GraphKey, "Graphology", Glyph.Edit, True)
        }
    End Function

    ''' <summary>Menu shown beside the Prashan Kundli screen.</summary>
    Public Shared Function PrashanOrder() As IReadOnlyList(Of SideItem)
        Return New SideItem() {
            Item(DetailedKey, "Detailed Horoscope", Glyph.Contact, True),
            Item(MediumKey, "Medium Horoscope", Glyph.Document, True),
            Item(KundliKey, "Kundli", Glyph.Star, True),
            Item(VarshKey, "Varsh Phal", Glyph.Calendar, True),
            Item(MatchKey, "Match Making", Glyph.Contact, True),
            Item(PrashanKey, "Prashan Kundli", Glyph.Info, True),
            Item(MuhuratKey, "Muhurat", Glyph.CalendarDay, True),
            Item(SearchKey, "Search Record", Glyph.Search, True)
        }
    End Function

    Private Shared Function Item(key As String, text As String, glyph As String, enabled As Boolean) As SideItem
        Return New SideItem With {.Key = key, .Text = text, .Glyph = glyph, .Enabled = enabled}
    End Function
End Class
