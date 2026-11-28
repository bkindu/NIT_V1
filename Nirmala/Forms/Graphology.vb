' VB6: Graphology. Graphology reading. No SQL.

Partial Public Class Graphology
    Public Sub New()
        InitializeComponent()
        Dim host = Application.OpenForms.OfType(Of mdi_Nirmala)().FirstOrDefault()
        If host IsNot Nothing Then MdiParent = host
    End Sub
Private Sub Cmd_OK_Click() Handles Cmd_OK.Click
    'GRAPHOLOGY (Originally coded around 1997)
    'Edited during March, 2013
    
    Tx = ""
    iLM = 10 'Formatting of Text on paper
    
    'Graphology_Introduction:
    Txt = "GRAPHOLOGY READING OF " & UCase(sNativeName)
    tt(Space(CInt(40 - Len(Txt) / 2)) & Txt)
    tt("")
    
    tt(Space(iLM) & "    Graphology is  the  study   of   a   person's  character  and")
    tt(Space(iLM) & "accomplishments through the medium of his (we refer to the writer")
    tt(Space(iLM) & "as `he', may it be `she',  for  the  sake  of  convenience) hand-")
    tt(Space(iLM) & "writing.  It is worthwhile  mentioning  that this science can not")
    tt(Space(iLM) & "foretell about the future. Today Graphology is universally recog-")
    tt(Space(iLM) & "nized by the medical and legal professions. No matter how you are")
    tt(Space(iLM) & "taught to write at school, your handwriting will eventually  take")
    tt(Space(iLM) & "on your own personal  style  and  become a unique  guide to  your")
    tt(Space(iLM) & "character.If the specimen of writing produced to the Graphologist")
    tt(Space(iLM) & "for analysis is not written in natural style, it may lead to some")
    tt(Space(iLM) & "confusions to the analyst. I have analysed hundreds of anonymous")
    tt(Space(iLM) & "letters as well as writings and prepared some amazing analyses by")
    tt(Space(iLM) & "the grace of God.")
    
    tt(Space(iLM) & StrDup(65, "-"))
    
    tt(Space(iLM) & "A: WRITING IN GENERAL")
    tt(Space(iLM) & "(i) Margins on paper while writing")
    
    Select Case Cmb_Margins.Text
    
    Case "Left margin very small or no left margin"
        tt(Space(iLM) & "LEFT MARGIN VERY SMALL OR NO LEFT MARGIN")
        tt(Space(iLM) & "    You are like  the swimmer  who clings to the  edge  of the")
        tt(Space(iLM) & "pool being too much cautious. You lack self-confidence in initiat-")
        tt(Space(iLM) & "ing new ventures. Either  you are  clinging to the past or you are")
        tt(Space(iLM) & "much calculative and economical, refusing to make a grand entrance.")
    
    Case "Left margin very wide"
    tt(Space(iLM) & "LEFT MARGIN VERY WIDE")
    tt(Space(iLM) & "    The writer may have a need to demonstrate that he has cut")
    tt(Space(iLM) & "himself off from his background and can be successful on his own.")
    
    Case "Left margin increasing step by step per line"
    tt(Space(iLM) & "LEFT MARGIN INCREASING STEP BY STEP PER LINE")
    tt(Space(iLM) & "    You are more interested in  the  thoughts  being expressed")
    tt(Space(iLM) & "than in the looks of the people - your aesthetic  sense  overpower")
    tt(Space(iLM) & "your caution.  Also a  sign  of  extravagance.  You may save money")
    tt(Space(iLM) & "for necessities yet  spent it on some beautiful object that satis-")
    tt(Space(iLM) & "fied you  aesthetically.  The overriding desire here is to possess")
    tt(Space(iLM) & "something of   beauty   rather  than something of practical value.")
    tt(Space(iLM) & "Generosity will often overcome your desire to be sensible.You seem")
    tt(Space(iLM) & "to spend instinctively- and this includes energy as well as money.")
    
    Case "Left margin decreasing step by step per line"
    tt(Space(iLM) & "LEFT MARGIN DECREASING STEP BY STEP PER LINE")
    tt(Space(iLM) & "    There is evidence  of  the sense of economy overcoming the")
    tt(Space(iLM) & "aestheticism in your  nature.  You may desire to surround yourself")
    tt(Space(iLM) & "with objects of beauty,and you do so momentarily but very soon you")
    tt(Space(iLM) & "begin to feel the  necessity  to  make  up for your lavishness and")
    tt(Space(iLM) & "economize in other things. Generally  experience  teach  you to be")
    tt(Space(iLM) & "thrifty, no matter how much money you might have. Consequently you")
    tt(Space(iLM) & "compromise by spending on some things and economizing on others.")
    
    Case "Left margin uneven and untidy"
    tt(Space(iLM) & "LEFT MARGIN UNEVEN AND UNTIDY")
    tt(Space(iLM) & "    You are inconsistent  and not always concerned  with keep-")
    tt(Space(iLM) & "ing order around you.  You have a rationale  about  spending money")
    tt(Space(iLM) & "or energy and is often referred to as mixed up.")
    
    Case "Right margin very small or no right margin"
    tt(Space(iLM) & "RIGHT MARGIN VERY SMALL OR NO RIGHT MARGIN")
    tt(Space(iLM) & "    You can not ignore your surroundings and very much invol-")
    tt(Space(iLM) & "ved with everyone and everything around you. You have no fears of")
    tt(Space(iLM) & "the future and meets it head-on.")
    
    Case "Right margin very wide"
    tt(Space(iLM) & "RIGHT MARGIN WIDE")
    tt(Space(iLM) & "    You think/fear the future and do not really want to face")
    tt(Space(iLM) & "upto it.  You like things to look beautifully arranged.")
    
    Case "Upper margin wide"
    tt(Space(iLM) & "UPPER MARGIN WIDE")
    tt(Space(iLM) & "    You have a low opinion of yoursel Or you want to become")
    tt(Space(iLM) & "more than that you presently are.  Perhaps you feel that you have")
    tt(Space(iLM) & "not been able to make the grade expected of you or perhaps he are")
    tt(Space(iLM) & "just pessimistic.")
    
    Case "Upper margin narrow"
    tt(Space(iLM) & "UPPER MARGIN NARROW")
    tt(Space(iLM) & "    You do not make your distance from your elders/superiors.")
    tt(Space(iLM) & "You show a dislike of formality and lack of respect. But you will")
    tt(Space(iLM) & "show ambition.")
    
    Case "All margins normal"
    tt(Space(iLM) & "NORMAL MARGIN ALL AROUND")
    tt(Space(iLM) & "    You are just, disciplined and clear-hearted.  Motto of")
    tt(Space(iLM) & "your life is, 'Live and let live'.")
    
    Case "All margins narrow"
    tt(Space(iLM) & "NARROW MARGIN ALL AROUND")
    tt(Space(iLM) & "    You  place  comfort  and  practical needs  ahead  of  good")
    tt(Space(iLM) & "taste.  You may select a sofa primarily  because it is comfortable")
    tt(Space(iLM) & "and reasonably priced, with  little  regard  for  its  appearance.")
    tt(Space(iLM) & "Sometimes you show expansiveness,yet you are apt to save on little")
    tt(Space(iLM) & "things.")
    
    Case "All margins wide"
    tt(Space(iLM) & "WIDE MARGINS ALL AROUND")
    tt(Space(iLM) & "    You seem to go hand-in-hand with a sensitive, artistic")
    tt(Space(iLM) & "nature.  You may come near to being a VAIRAGI.")
    
    Case "All margins like a picture frame"
    tt(Space(iLM) & "BEAUTIFICATION WITH REGARD TO MARGINS")
    tt(Space(iLM) & "    You are of innately  good taste,aesthetic sense conditions")
    tt(Space(iLM) & "everything you do.You have a setting for everything you do,possess")
    tt(Space(iLM) & "a sense of the fitness of things & your good taste extends to your")
    tt(Space(iLM) & "behaviour. You have an  instinctive  love  for  order, harmony and")
    tt(Space(iLM) & "balance in your surroundings and often in your thinking, too.")
    End Select
    '---------------------------------------------------------------------------
    
    '2. SIZE OF WRIRING
    If Cmb_Size.Text = "Large size" Then
        tt(Space(iLM) & "LARGE WRITING")
        tt(Space(iLM) & "    Large  writing is a sign of ambition, a desire to `think'")
        tt(Space(iLM) & "big.  You can be very successful unless you control carelessness.")
        tt(Space(iLM) & "You enjoy the limelight and being in the public eye.")
    
    ElseIf Cmb_Size.Text = "Small size" Then
        tt(Space(iLM) & "SMALL writing")
        tt(Space(iLM) & "    Your writing shows power of concentration and tendency to")
        tt(Space(iLM) & "be modest.  You like publicity  and  sometimes  have  feelings of")
        tt(Space(iLM) & "inferiority.  You tend to be objective in your outlook and prefer")
        tt(Space(iLM) & "to concentrate on details. You are cautious  by  nature  and  are")
        tt(Space(iLM) & "unwilling to express definite opinions.  Energies go to the brain")
        tt(Space(iLM) & "and everything is intellectualized.")
    
    ElseIf Cmb_Size.Text = "Medium size" Then
        tt(Space(iLM) & "MEDIUM SIZED WRITING")
        tt(Space(iLM) & "    As you write medium sized letters, you possess an normal,")
        tt(Space(iLM) & "methodical mind, devoid of pride and vulgar display. You are doer")
        tt(Space(iLM) & "rather than thinker.")
    
    End If
    '-----------------------------------------------------------------------
    
    '3. SLANT OR SLOPE OF WRITING
    tt(Space(iLM) & "SLANT (ANGLE OF INCLINATION)")
    tt(Space(iLM) & "    Whether left-slanted, vertical, rightward, varying angles.")
    tt(Space(iLM) & "Relates to introversion, extroversion, combination of both, show-")
    tt(Space(iLM) & "ing the person's approach to life.")
    
    If Cmb_Slant.Text = "Left slant of writing" Then
    tt(Space(iLM) & "LEFT SLANTED WRITING")
    tt(Space(iLM) & "    As your writing slopes to  the  left, you may be unwilling")
    tt(Space(iLM) & "to go out and fight  the world.  You take  interest in your homely")
    tt(Space(iLM) & "or indoor  affairs and possess ignoring attitude. You tend to stay")
    tt(Space(iLM) & "in your shells, hide your emotions and set up a defensive, passive")
    tt(Space(iLM) & "attitude. Though  you  possess intellectual brain yet your talents")
    tt(Space(iLM) & "will be recognized at a belated stage.")
    
    ElseIf Cmb_Slant.Text = "Right slant of writing" Then
    tt(Space(iLM) & "RIGHT SLANTED WRITING")
    tt(Space(iLM) & "    As your writing slants to the right, you come forward")
    tt(Space(iLM) & "to meet other people and fight the world.  You are demonstrative,")
    tt(Space(iLM) & "like to show your feelings and take an active part in life.If the")
    tt(Space(iLM) & "writing has an exaggerated slope,then the heart (emotions) of the")
    tt(Space(iLM) & "writer rules the head (reasoning).")
    
    ElseIf Cmb_Slant.Text = "Varying slant of writing" Then
    tt(Space(iLM) & "VARYING SLANT OF WRITING")
    tt(Space(iLM) & "    As your writing is sometimes  left  slanted and sometimes")
    tt(Space(iLM) & "right slanted.  Therefore, it  makes you  an unpredictable person")
    tt(Space(iLM) & "with changing moods and chanding inclinations.  You are unsettled")
    tt(Space(iLM) & "and experimenting with all kinds of thoughts and ideas, trying to")
    tt(Space(iLM) & "find the most acceptable way of life.")
    
    ElseIf Cmb_Slant.Text = "Exaggerated (Abnormal) left or right slant of writing" Then
    tt(Space(iLM) & "EXAGGERATED (ABNORMAL) SLOPE OF LETTERS")
    tt(Space(iLM) & "    Great emotional susceptibility and little control over")
    tt(Space(iLM) & "the  temperament.  This is also an indication of repression of")
    tt(Space(iLM) & "emotions resulting into unhealthy thoughts.")
    
    ElseIf Cmb_Slant.Text = "Vertical or upright slant of writing" Then
    tt(Space(iLM) & "VERTICAL OR UPRIGHT SLANT OF WRITING")
    tt(Space(iLM) & "    The closer the letters  are to being upright or vertical,")
    tt(Space(iLM) & "the more control does the writer have over himsel  You are full")
    tt(Space(iLM) & "of reasoning, calm,  self-reliance and a neutral attitude towards")
    tt(Space(iLM) & "most things. Thus,simplicity, subordination and idealistic nature")
    tt(Space(iLM) & "is indicated.")
    
    End If
    '----------------------------------------------------------
    
    '4. REGULARITY IN WRITING
    If Cmb_Regularity.Text = "Regular pattern" Then
    tt(Space(iLM) & "REGULARITY IN WRITING")
    tt(Space(iLM) & "    Just as the writing is steady, disciplined and symmetri-")
    tt(Space(iLM) & "cal - so is the person.  He is unlikely tobe late for an appoint-")
    tt(Space(iLM) & "ment and requires a calm and ordered life.")
    tt(Space(iLM) & "    Typical jobs: Army, Navy or Air Force, or Civil Services.")
    
    ElseIf Cmb_Regularity.Text = "Irregular pattern" Then
    tt(Space(iLM) & "IRREGULARATY IN WRITING")
    tt(Space(iLM) & "    The writing mirrors the writer in an obvious way.  He")
    tt(Space(iLM) & "can be disorderly, lack discipline (do not like to be guided or")
    tt(Space(iLM) & "or reined by anyone) and be unsure of what he wants to do (being")
    tt(Space(iLM) & "creative), apart from pursuing variety and change.  People with")
    tt(Space(iLM) & "irregular writing may be highly original thinkers. They like to")
    tt(Space(iLM) & "to in unnecessary details of things, hence sometimes become fault")
    tt(Space(iLM) & "finding.")
    
    End If
    '----------------------------------------------------------
    '5.LEGIBILITY OF WRITING
    If Cmb_Legibility.Text = "Plain writing (without flourishes & legible)" Then
    tt(Space(iLM) & "PLAIN WRITING (without flourishes & is legible)")
    tt(Space(iLM) & "    Because your writing is quite plain, it is an indication")
    tt(Space(iLM) & "of  clear thinking, frankness and good mental balance.  You want")
    tt(Space(iLM) & "tobe understood by others and are cooperative.")
    
    ElseIf Cmb_Legibility.Text = "Illegible but neat" Then
    tt(Space(iLM) & "ILLEGIBLE BUT NEAT WRITING")
    tt(Space(iLM) & "    It is an  indication  of ambiguity  or  sometimes  deceit.")
    tt(Space(iLM) & "Nobody else is likely to know what you are thinking  for  you may")
    tt(Space(iLM) & "give lip service to an idealistic  purpose  but  act in an under-")
    tt(Space(iLM) & "ground way.  Because  of  your  superior intellect, you can prove")
    tt(Space(iLM) & "much dangerous for your enemies.")
    
    ElseIf Cmb_Legibility.Text = "Illegible and untidy" Then
    tt(Space(iLM) & "ILLEGIBLE AND UNTIDY WRITING")
    tt(Space(iLM) & "    This is an indication  of  carelessness  in you.  You act")
    tt(Space(iLM) & "only when you are in mood or are activated for an action  of your")
    tt(Space(iLM) & "choice. You are hasty by nature and want to finish the undertaken")
    tt(Space(iLM) & "job as early as possible.")
    
    ElseIf Cmb_Legibility.Text = "Uselss flourishes" Then
    tt(Space(iLM) & "MANY FLOURISHES ATTACHED TO LETTERS")
    tt(Space(iLM) & "    You like the relatives or friends where your talents and")
    tt(Space(iLM) & "merits  are  recognized  though  they may not be fruitful to you")
    tt(Space(iLM) & "financially or otherwise.  In  some  persons  it  shows artistic")
    tt(Space(iLM) & "qualities.")
    
    End If
    '----------------------------------------------------------
    
    '6. PRESSURE WHILE WRITING
    If Cmb_Pressure.Text = "Heavy Pressure while Writing" Then
    tt(Space(iLM) & "HEAVY PRESSURE ")
    tt(Space(iLM) & "    The writer is full of energy  and vitality  and  greater")
    tt(Space(iLM) & "sensuousness to forms, colour and  music. He feels deeply. He is")
    tt(Space(iLM) & "material and worldly. He  has  an  interest  in things, concrete")
    tt(Space(iLM) & "objects, work in which he uses physical energy.")
    
    ElseIf Cmb_Pressure.Text = "Light Pressure while Writing" Then
    tt(Space(iLM) & "LIGHT PRESSURE")
    tt(Space(iLM) & "    You are sensitive, soft-spoken  and perceptive.  You dis-")
    tt(Space(iLM) & "like the unpleasant things of life - the noise  and  the voilence")
    tt(Space(iLM) & " - and prefer to concentrate on the finer aspects. You  are  more")
    tt(Space(iLM) & "strong mentally than physically.You are more interested in people")
    tt(Space(iLM) & "and social activity. Intuitive qualities  are also experienced by")
    tt(Space(iLM) & "you.")
    
    End If
    '---------------------------------------------------------
    '7. ZONES OF WRITING
    If Cmb_Zones.Text = "1.Upper, Middle & Lower - all zones Equal" Then
    tt(Space(iLM) & "ALL ZONES EQUAL")
    tt(Space(iLM) & "    People who stick to the this type have a good sense of")
    tt(Space(iLM) & "proportion.")
    
    ElseIf Cmb_Zones.Text = "2.Upper Large, Middle & Lower Small" Then
    tt(Space(iLM) & "UPPER ZONE LARGE, MIDDLE AND LOWER ZONES SMALL")
    tt(Space(iLM) & "    This writer is hard-working and aims high, but has little")
    tt(Space(iLM) & "social confidence of business sense.  Shows sensitivity, an emo-")
    tt(Space(iLM) & "tional nature, musical  responsiveness.   Writer  permits himself")
    tt(Space(iLM) & "emotional expression.")
    
    ElseIf Cmb_Zones.Text = "3.Upper Large, Middle Small & Lower Large" Then
    tt(Space(iLM) & "UPPER AND LOWER ZONES LARGE, MIDDLE ZONES SMALL")
    tt(Space(iLM) & "    In writing of this kind, high ambition is matched by")
    tt(Space(iLM) & "physical stamina and good business sense.  But the writer may")
    tt(Space(iLM) & "feel dissatisfied with his success and always be on the look-")
    tt(Space(iLM) & "out for something more.")
    
    ElseIf Cmb_Zones.Text = "4.Upper Small, Middle Average & Lower Large" Then
    tt(Space(iLM) & "LOWER ZONE LARGE, MIDDLE ZONE AVRAGE, UPPER ZONE SMALL")
    tt(Space(iLM) & "    This type of writer is very down to earth, with strong")
    tt(Space(iLM) & "instincts, and a good business sense.  He may have a sensual")
    tt(Space(iLM) & "nature.")
    
    ElseIf Cmb_Zones.Text = "5.Upper Small, Middle Large & Lower Large" Then
    tt(Space(iLM) & "MIDDLE AND LOWER ZONES LARGE, UPPER ZONE SMALL")
    tt(Space(iLM) & "    This writer has a good business sense and acts according")
    tt(Space(iLM) & "to his instincts.  He is socially self-confident.")
    
    ElseIf Cmb_Zones.Text = "6.Upper Large, Middle Large & Lower Small" Then
    tt(Space(iLM) & "UPPER AND MIDDLE ZONE LARGE, LOWER ZONE SMALL")
    tt(Space(iLM) & "    This is a sign of great ambition and self-confidence.")
    tt(Space(iLM) & "But the writer's personality is very shallow.  If the downward")
    tt(Space(iLM) & "strokes are extremely stunted, it could be that he suppresses")
    tt(Space(iLM) & "his instincts too much.")
    
    ElseIf Cmb_Zones.Text = "7.Upper Small, Middle Large & Lower Small" Then
    tt(Space(iLM) & "MIDDLE ZONE LARGE, UPPER AND LOWER ZONES SMALL")
    tt(Space(iLM) & "    People who give their letters large bodies but little")
    tt(Space(iLM) & "else live for the present.  They enjoy gossip and like being")
    tt(Space(iLM) & "socially involved.  They are not over interested in making money")
    tt(Space(iLM) & "Women tend to write like this.")
    
    End If
    '---------------------------------------------------------
    
    '8.DOMINATING ZONE - UPPER, MIDDLE OR LOWER
    If Cmb_ZoneDominating.Text = "1.Dominating Upper Zone" Then
    tt(Space(iLM) & "DOMINATING UPPER ZONE")
    tt(Space(iLM) & "    Dominating upper zone in your handwriting shows that you")
    tt(Space(iLM) & "are imaginative and idealistic. Fantasies and dreams are predomi-")
    tt(Space(iLM) & "nantly marked in you.  Dreams are generally beyond your  reach or")
    tt(Space(iLM) & "you feel yourself unsatisfied without any apparent cause.")
    
    ElseIf Cmb_ZoneDominating.Text = "2.Dominating Middle Zone" Then
    tt(Space(iLM) & "DOMINATING MIDDLE ZONE")
    tt(Space(iLM) & "    You are adjustable by nature and cope with  the reality of")
    tt(Space(iLM) & "everyday life. You function well in relation to the outside world.")
    tt(Space(iLM) & "Your work  may be a practical solution to your problems not fulfil")
    tt(Space(iLM) & "you emotionally, but having made the compromise, you may accept it")
    tt(Space(iLM) & "philosophically and find expression  for  your  repressed needs in")
    tt(Space(iLM) & "hobbies. Or you may become dependent  on  others without realizing")
    tt(Space(iLM) & "your potential for enjoying independence.You can cope with reality")
    tt(Space(iLM) & "on a common sense basis.  Fantasies do  not push you to strive for")
    tt(Space(iLM) & "goals beyond your goals.  You  have  felt  secure  and  loved from")
    tt(Space(iLM) & "childhood and do  not  need to  retreat into fantasy  for love and")
    tt(Space(iLM) & "security.")
    
    ElseIf Cmb_ZoneDominating.Text = "3.Dominating Lower Zone" Then
    tt(Space(iLM) & "DOMINATING LOWER ZONE")
    tt(Space(iLM) & "    You love sports and outdoor activity.  Also shows that")
    tt(Space(iLM) & "you are quite capable of satisfying your life partner.")
    
    End If
    '---------------------------------------------------------
    
    '9 LINES
    tt(Space(iLM) & "BASICS ABOUT LINES (FALLING Or RISING)")
    tt(Space(iLM) & "    Whether ascending,descending,wavy and uneven (disturbed).")
    tt(Space(iLM) & "Relates to spirits and moods, attitudes, feelings; tells if the")
    tt(Space(iLM) & "person is optimistic, pessimistic, skeptical, cynical, buoyant,")
    tt(Space(iLM) & "cheerful, ambitious; if downward, relates to depression, morbi-")
    tt(Space(iLM) & "dity, unhappiness,hopelessness, or lack of physical vitality.")
    
    If Cmb_Lines.Text = "1.Text increasing as we read on (beginning-end)" Then
    tt(Space(iLM) & "TEXT INCREASING IN SIZE TOWARDS THE END OF LINE/WORD")
    tt(Space(iLM) & "    A tendency to  impulsiveness  overcoming  caution in you.")
    tt(Space(iLM) & "Generally arising from the tendencies of the emotions to override")
    tt(Space(iLM) & "your cool reasoning.  It is a  sign  of  frankness,  honesty  and")
    tt(Space(iLM) & "sincerity.  During  childhood  you  were like the child who says,")
    tt(Space(iLM) & "My mother days to tell you that she is not home.")
    
    ElseIf Cmb_Lines.Text = "2.Text decreasing as we read on (beginning-end)" Then
    tt(Space(iLM) & "TEXT DECREASING IN SIZE TOWARDS THE END OF LINE/WORD")
    tt(Space(iLM) & "    It indicates that people feel you cunning.  You are being")
    tt(Space(iLM) & "considered cloaking the real meaning of your conversation or your")
    tt(Space(iLM) & "actions.  Discretion, tact and  diplomacy are all felt as you are")
    tt(Space(iLM) & "inclined to close in, tone down, become cautious in your words or")
    tt(Space(iLM) & "action.")
    
    ElseIf Cmb_Lines.Text = "3.Text equal in size in a line (beginning to end)" Then
    tt(Space(iLM) & "TEXT EQUAL IN SIZE IN A LINE (BEGINNING TO END)")
    tt(Space(iLM) & "    As size of letters/words is almost equal throughout a")
    tt(Space(iLM) & "line, it  indicates  an orderly, placid and unemotional mind.")
    
    End If
    '-----------------------------------------------------------
    
    '10.LINE DIRECTION (RISING, FALLING ETC.)
    If Cmb_LineDirection.Text = "1.Downward slope of lines" Then
    tt(Space(iLM) & "DESCENDING OR FALLING LINES")
    tt(Space(iLM) & "    Purposeful, well-balanced people  who  normally  write  in")
    tt(Space(iLM) & "straight lines can find their lines   suddenly  sinking when  they")
    tt(Space(iLM) & "are overworked or ill.  But If this writing is a  regular  feature")
    tt(Space(iLM) & "in your case, it indicates that you  are  pessimist.  You are also")
    tt(Space(iLM) & "affected by fatigue, discouragement and fatalism.")
    
    ElseIf Cmb_LineDirection.Text = "2.Upward slope of lines" Then
    tt(Space(iLM) & "ASCENDING OR RISING LINES")
    tt(Space(iLM) & "    You are an optimist.You refuse to let anything affect your")
    tt(Space(iLM) & "good mood and high hopes. This is a good sign of great ambition of")
    tt(Space(iLM) & "you enabling you to feel well prepared to overcome the obstacles of")
    tt(Space(iLM) & "your life.")
    
    ElseIf Cmb_LineDirection.Text = "3.Concave lines" Then
    tt(Space(iLM) & "CONCAVE TYPE LINES")
    tt(Space(iLM) & "    You have control over your passions.  Pleasure and pain")
    tt(Space(iLM) & "are indifferent  to you.  You will show great courage in facing")
    tt(Space(iLM) & "difficulties.")
    
    ElseIf Cmb_LineDirection.Text = "4.Convex lines" Then
    tt(Space(iLM) & "CONVEX TYPE LINE DIRECTION")
    tt(Space(iLM) & "    You lack physical stamina, or there is lack of interest")
    tt(Space(iLM) & "in you in initiating any enterprise.")
    
    ElseIf Cmb_LineDirection.Text = "5.Horizontal lines" Then
    tt(Space(iLM) & "HORIZONTAL LINES")
    tt(Space(iLM) & "    You  are  disciplined,  punctual,  orderly,  clear-minded,")
    tt(Space(iLM) & "logical  and  do  not care a  fig  for vain  hopes or  unjustified")
    tt(Space(iLM) & "fears.")
    
    End If
    '--------------------------------------------------------
    
    '11.SPACE BETWEEN LINES
    If Cmb_LinesSpace.Text = "1.Wide space between the lines" Then
    tt(Space(iLM) & "WIDE SPACE BETWEEN WORDS/LINES")
    tt(Space(iLM) & "    Because you leave large gaps  between  your  words/lines,")
    tt(Space(iLM) & "therefore, you are clear minded. You find yourself unable to con-")
    tt(Space(iLM) & "ceal any secret, somehow you give an hint to the listner. It is a")
    tt(Space(iLM) & "sign of broadmindedness or carelessness in you.")
    
    ElseIf Cmb_LinesSpace.Text = "2.Narrow space between the lines" Then
    tt(Space(iLM) & "NARROW SPACE BETWEEN LINES")
    tt(Space(iLM) & "    Notice how the loops of the top line get mixed up with")
    tt(Space(iLM) & "the loops of the bottom line.  They mingle together and justle")
    tt(Space(iLM) & "each other.  People who write like this are not clear-thinking")
    tt(Space(iLM) & "or well organised.")
    tt(Space(iLM) & "    There is very small space  between the words written you,")
    tt(Space(iLM) & "therefore, you like people  around you most of the time.  You can")
    tt(Space(iLM) & "be indiscriminate about his choice of friends.")
    
    ElseIf Cmb_LinesSpace.Text = "3.Well/Equal space between the lines" Then
    tt(Space(iLM) & "WELL SPACED WORDS/EQUAL SPACE BETWEEN THE LINES")
    tt(Space(iLM) & "    This shows that you are of a balanced personality.")
    tt(Space(iLM) & "You like an orderly, disciplined and punctual life.")
    
    ElseIf Cmb_LinesSpace.Text = "4.Unequal space between the lines" Then
    tt(Space(iLM) & "UNEQUAL SPACE BETWEE WORDS/LINES")
    tt(Space(iLM) & "    This is an indication  of artistic  nature  and  versatile")
    tt(Space(iLM) & "personality.")
    
    End If
    '------------------------------------------------------------------
    
    '12.WIDTH IN WORDS
    If Cmb_WidthWords.Text = "Wide word spacing" Then
    tt(Space(iLM) & "WIDE WORD SPACING")
    tt(Space(iLM) & "    Either this is an indication of carelessness in you or")
    tt(Space(iLM) & "clear mindedness.")
    
    ElseIf Cmb_WidthWords.Text = "Narrow word spacing" Then
    tt(Space(iLM) & "NARROW WORD SPACING")
    tt(Space(iLM) & "    You like people around you most of the time.  You can be")
    tt(Space(iLM) & "indiscriminate about your choice of friends.")
    
    End If
    '---------------------------------------------------------
    
    '13.TERMINAL OF WORDS
    If Cmb_TerminalOfWords.Text = "Ascending terminal of words" Then
    tt(Space(iLM) & "     Shows aspiration, of even disposiltion and of")
    tt(Space(iLM) & "pleasantry.  These people must have other people around to be")
    tt(Space(iLM) & "happy, and they tend to act in such a way that others are ")
    tt(Space(iLM) & "attracted to them.  Shows gratitude and optimism.")
    
    ElseIf Cmb_TerminalOfWords.Text = "Descending terminal of words" Then
    tt(Space(iLM) & "     Practical mindedness and love of money")
    
    ElseIf Cmb_TerminalOfWords.Text = "Horizontal (without hook) terminal of words" Then
    tt(Space(iLM) & "     Generosity, kindness, affection and curiosity.")
    
    ElseIf Cmb_TerminalOfWords.Text = "Horizontal (with hook) terminal of words" Then
    tt(Space(iLM) & "     Determination and tenacity of purpose.")
    
    ElseIf Cmb_TerminalOfWords.Text = "Short (Narrower) terminal of words" Then
    tt(Space(iLM) & "     Economical nature, sometimes depression.")
    
    ElseIf Cmb_TerminalOfWords.Text = "Enlarged terminal of words" Then
    tt(Space(iLM) & "     Extravaganced, generosity, exaltation.")
    
    ElseIf Cmb_TerminalOfWords.Text = "Heavy pressure on terminal of words" Then
    tt(Space(iLM) & "     Shows possessiveness.")
    
    ElseIf Cmb_TerminalOfWords.Text = "Ending of words with curved line" Then
    tt(Space(iLM) & "     Deception, miserliness.")
    
    ElseIf Cmb_TerminalOfWords.Text = "Graceful ending of words" Then
    tt(Space(iLM) & "     Fond of harmony, rhythm, beauty in nature and are ")
    tt(Space(iLM) & " themselves in harmony with it.")
    
    ElseIf Cmb_TerminalOfWords.Text = "Terminal of words turning back" Then
    tt(Space(iLM) & "     Conflicting ideas, hesitancy.")
    
    End If
    '---------------------------------------------------------
    
    '14.WRITING LETTERS THIN OR THICK (USES FINE OR BOLD NIB)
    If Cmb_ThinThickWords.Text = "Thin strokes (clearly marked - threaded are illegible)" Then
    tt(Space(iLM) & "THIN STROKES")
    tt(Space(iLM) & "    Thin or sharp writing often suggests a puritan streak, a")
    tt(Space(iLM) & "lack of sensuality and interests that are predominantly intellec-")
    tt(Space(iLM) & "tual and spiritual.")
    
    ElseIf Cmb_ThinThickWords.Text = "Thick strokes (brush like)" Then
    tt(Space(iLM) & "THICK STROKESE")
    tt(Space(iLM) & "    These are thick, brushlike strokes. People who write in")
    tt(Space(iLM) & "this way tend to be self-indulgent.  They enjoy life and want")
    tt(Space(iLM) & "all the good things.  The blurred outline suggests sensuality")
    tt(Space(iLM) & "and softness.")
    tt(Space(iLM) & "    Typical jobs: Gardening, breeding, farming, or anything")
    tt(Space(iLM) & "that means living close to nature.  People with this kind of")
    tt(Space(iLM) & "writing can be restaurateurs or publicans.")
    
    ElseIf Cmb_ThinThickWords.Text = "Threadlike writing (strokes)" Then
    tt(Space(iLM) & "THREAD LIKE WRITING")
    tt(Space(iLM) & "    People who write in this thread-like  way  are  insecure,")
    tt(Space(iLM) & "uncertain and are unable to make definite, clear-cut decisions.")
    tt(Space(iLM) & "If this is a rapid scrawl, is an indication of precipitation and")
    tt(Space(iLM) & "lack of concentration.  Writing can become thread-like when the")
    tt(Space(iLM) & "writer is overworked, under strain and finding it difficult gene-")
    tt(Space(iLM) & "rally to make up his mind.")
    
    End If
    '-----------------------------------------------------------
    
    '15.WIDTH BETWEEN LETTERS
    If Cmb_WidthOfLetters.Text = "Narrow width between letters" Then
    tt(Space(iLM) & "NARROW WIDTH BETWEEN LETTERS/WORDS")
    tt(Space(iLM) & "    You tend to hold restricted views.  You  are disciplined")
    tt(Space(iLM) & "and have inner strength, but all  this  can be hidden  beneath a")
    tt(Space(iLM) & "cloak of shyness and inhibition.  People feel that you are some-")
    tt(Space(iLM) & "times economical to the point of meanness.")
    tt(Space(iLM) & "    There is very small space  between the words written you,")
    tt(Space(iLM) & "therefore, you like people  around you most of the time.  You can")
    tt(Space(iLM) & "be indiscriminate about his choice of friends.")
    
    ElseIf Cmb_WidthOfLetters.Text = "Broad width between letters" Then
    tt(Space(iLM) & "BROAD WIDTH BETWEEN LETEERS/WORDS")
    tt(Space(iLM) & "    You talk and move freely,  and  prefer  to  travel as much")
    tt(Space(iLM) & "as your  resources  permit.  You set out to achieve your goal with")
    tt(Space(iLM) & "great purpose, but may ruin everything by doing something rash and")
    tt(Space(iLM) & "uncontrolled.You are hasty,sometimes irresponsible and extravagant")
    tt(Space(iLM) & "lacking the sense of proportion.")
    
    ElseIf Cmb_WidthOfLetters.Text = "Normal width between letters" Then
    tt(Space(iLM) & "WELL-SPACED WORDS/LETTERS")
    tt(Space(iLM) & "    You  are  punctual, disciplined.  You  are  neither irres-")
    tt(Space(iLM) & "ponsible  or  extravagant  nor meanminded.")
    tt(Space(iLM) & "    This shows that you are of a balanced personality.")
    tt(Space(iLM) & "You like an orderly, disciplined and punctual life.")
    
    
    End If
    '------------------------------------------------------------
    
    '16.JOINING BETWEEN LETTERS
    If Cmb_JoiningLetters.Text = "Disconnected letters" Then
    tt(Space(iLM) & "DISCONNECTED LETTERS ")
    tt(Space(iLM) & "    As you do not join your letters  together,  it  indicates")
    tt(Space(iLM) & "that you concentrate on detail rather than the whole.  You can be")
    tt(Space(iLM) & "the kind of boss who does not apparently notice all your subordi-")
    tt(Space(iLM) & "nates have achieved, but picks on the  one  mistake.  But you are")
    tt(Space(iLM) & "brilliant, come up with original ideas.")
    
    ElseIf Cmb_JoiningLetters.Text = "Connected letters" Then
    tt(Space(iLM) & "CONNECTED LETTERS")
    tt(Space(iLM) & "    The person who links his letters together sees the")
    tt(Space(iLM) & "logical order in which things ought to be done and problems")
    tt(Space(iLM) & "solved.  His conversatiion flows easily and he mixes well with")
    tt(Space(iLM) & "other people because he understands relationships. It also shows")
    tt(Space(iLM) & "diligence, conscientiousness and general efficiency.")
    tt(Space(iLM) & "    If letters are not so beautifully joined, it shows an")
    tt(Space(iLM) & "enthusiastic but hasty nature, the type of person who has some-")
    tt(Space(iLM) & "thing to say, and loses as little time as possible in saying it.")
    tt(Space(iLM) & "He is frank in expression an opinion.")
    
    ElseIf Cmb_JoiningLetters.Text = "Gap between 1st & following letters" Then
    tt(Space(iLM) & "GAP BETWEEN THE 1ST LETTER & FOLLOWING LETTERS OF A WORD")
    tt(Space(iLM) & "    This is very good  sign to have  in one's  writing.  This")
    tt(Space(iLM) & "shows that you  possess  an  intuitive  nature or you see what is")
    tt(Space(iLM) & "likely to happen and make the necessary preparations.")
    
    ElseIf Cmb_JoiningLetters.Text = "Gaps with regularity after every 3-4 letters" Then
    tt(Space(iLM) & "GAPS WITH REGULARITY, AFTER EVERY 3-4 LETTERS OF A WORD")
    tt(Space(iLM) & "    This is a very good sign to have in your handwriting.This")
    tt(Space(iLM) & "is an indication of mental  balance and an ability for consistent")
    tt(Space(iLM) & "and logical thought in you.")
    
    End If
    '------------------------------------------------------------
    
    '17.FORMS OF LETTERS
    If Cmb_FormsOfLetters.Text = "Angular form of letters" Then
    tt(Space(iLM) & "ANGLULAR WRITING")
    tt(Space(iLM) & "    Your writing is a script full of angles, so,it shows that")
    tt(Space(iLM) & "you are unyielding, exacting, often demanding and intolerant. You")
    tt(Space(iLM) & "are set in your habits - rigid & inflexible,and generally without")
    tt(Space(iLM) & "humor.  You are firm, strong minded, uncompromising and tense.You")
    tt(Space(iLM) & "have little sensitivity to other people.")
    
    ElseIf Cmb_FormsOfLetters.Text = "Arcades form of letters" Then
    tt(Space(iLM) & "ARCADE LIKE WRITING")
    tt(Space(iLM) & "    An arcade is a covered avenue or walk, shuttering out")
    tt(Space(iLM) & "the outside world.  The writer, in a similar gesture, covers")
    tt(Space(iLM) & "his thoughts, offering a formal face to the world.  He does")
    tt(Space(iLM) & "not like consulting others about what he considers his own")
    tt(Space(iLM) & "business, but prefers to make up his own mind.  High, arched")
    tt(Space(iLM) & "arcades are often found in the writing of sculptors, artists")
    tt(Space(iLM) & "and others who concentrate on shape and form.")
    
    ElseIf Cmb_FormsOfLetters.Text = "Garlands form of letters" Then
    tt(Space(iLM) & "GARLAND LIKE WRITING")
    tt(Space(iLM) & "    You are friendly,receptive, kind-hearted and lacking agg-")
    tt(Space(iLM) & "ression. Shows  a  keen  mind and a gentle  nature, with yielding")
    tt(Space(iLM) & "emotions.  It also indicates  that  there is an inner conflict in")
    tt(Space(iLM) & "you, of mental maturity and emotional immaturity.")
    
    ElseIf Cmb_FormsOfLetters.Text = "Round form of letters" Then
    tt(Space(iLM) & "ROUNDED LETTERS")
    tt(Space(iLM) & "    It shows  that  you are submissive.  You are obedient to")
    tt(Space(iLM) & "your elders or superiors and strictly follow the rules and regu-")
    tt(Space(iLM) & "lations of society. You are  yielding,  kind-heartedness  with a")
    tt(Space(iLM) & "tactful nature.")
    
    End If
    '------------------------------------------------------
    'Print #1,tab(Tb); "UPPER LOOPS"
    'Print #1,tab(Tb); "    Whether tall, unusually tall, short, wide, comppressed,"
    'Print #1,tab(Tb); "without initial stroke, firm, ragged, broken. Relates to upper"
    'Print #1,tab(Tb); "zone, to ideas, emotionalism, repression, mental clarity; where"
    'Print #1,tab(Tb); "the letter is broken or ragged it shows a heart condition."
    
    'Print #1,tab(Tb); "LOWER LOOPS"
    'Print #1,tab(Tb); "    Whether long and wide, greatly exaggerated and running"
    'Print #1,tab(Tb); "into the line below, short and ineffectual, without return stroke"
    'Print #1,tab(Tb); "(descending in single stroke), turning to the right on the down-"
    'Print #1,tab(Tb); "stroke, lhooked, lancelike, blunt, a loop within a loop. Relates"
    'Print #1,tab(Tb); "to lower zone, to materialism, physical vitality, sexual drive,"
    'Print #1,tab(Tb); "amount of energy expended, judgment and mathematical ability,"
    'Print #1,tab(Tb); "persistence, aggressiveness, obstinacy."
    
    '18.TYPES OF LOOPS
    If Cmb_TypeOfLoops.Text = "Compressed loops" Then
    tt(Space(iLM) & "COMPRESSED LOOP")
    tt(Space(iLM) & "     Show emotional depression, emotional tension, the result")
    tt(Space(iLM) & "of inhibitions and fears.")
    
    ElseIf Cmb_TypeOfLoops.Text = "Inflated lower part of loop" Then
    tt(Space(iLM) & "INFLATED LOOPS")
    tt(Space(iLM) & "     Domination of mind over the body.  Sensitivity, an emotional,")
    tt(Space(iLM) & "musical responsiveness, genrosity and sympathy")
    
    End If
    '----------------------------------------------------------
    
    '19.TYPES OF UPPER LOOP
    If Cmb_LoopUpper.Text = "Inflated loops above the line" Then
    tt(Space(iLM) & "     Domination of mind over the body.  Sensitivity, an emotional,")
    tt(Space(iLM) & "musical responsiveness and generosity.")
    
    ElseIf Cmb_LoopUpper.Text = "High upper loops (as in k, h, l)" Then
    tt(Space(iLM) & "Shows imagination, idealism, dreams, fantasies and religious")
    tt(Space(iLM) & "tendencies with superstitions overtones.  He has set")
    
    ElseIf Cmb_LoopUpper.Text = "Compressed upper loops (as in k, h, l)" Then
    tt(Space(iLM) & "     Shows emotional repression, emotional tension, the result of")
    tt(Space(iLM) & "inhibitions and fears.")
    
    ElseIf Cmb_TypeOfLoops.Text = "Elimination of initial stroke on the loop" Then
    tt(Space(iLM) & "     Intellectuality.  Does not waste time and energy.")
    
    ElseIf Cmb_LoopUpper.Text = "Broken upper loop" Then
    tt(Space(iLM) & "     This is an indication of chest or head problem.")
    End If
    '---------------------------------------------------------
    
    '20.TYPES OF LOWER LOOP
    If Cmb_LowerLoop.Text = "Inflated lower loops" Then
    tt(Space(iLM) & "     Writer concentrates chiefly on the physical side of things")
    tt(Space(iLM) & "and prefers outdoor work to any kind of study")
    
    ElseIf Cmb_LowerLoop.Text = "No lower loops" Then
    tt(Space(iLM) & "     Shows good judgement in the writer.")
    
    ElseIf Cmb_LowerLoop.Text = "Short ineffectual lower loops" Then
    tt(Space(iLM) & "     Shows muscular weakness or other devitalisation.")
    
    ElseIf Cmb_LowerLoop.Text = "Angular lower loops" Then
    tt(Space(iLM) & "     Shows aggresiveness and obstinacy.  Writer do not")
    tt(Space(iLM) & "give up without a struggle.")
    
    ElseIf Cmb_LowerLoop.Text = "Rightward turn on a down stroke" Then
    tt(Space(iLM) & "Showing generosity, sympathy and interest in people and a")
    tt(Space(iLM) & "desire to contribute in some way to bring the greatest good")
    tt(Space(iLM) & "to the greatest.")
    
    ElseIf Cmb_LowerLoop.Text = "Double loop in the lower part" Then
    tt(Space(iLM) & "     Indication of a peculiarity that stems from physical factors.")
    tt(Space(iLM) & "This also shows that the writer can be described as being compulsively")
    tt(Space(iLM) & "persistent.")
    
    ElseIf Cmb_LowerLoop.Text = "Return stroke to the left on the lower part" Then
    tt(Space(iLM) & "     Shows clannishness, also an exacting quality in the writer and a ")
    tt(Space(iLM) & "tendency to be ceremonious about petty details.")
    
    ElseIf Cmb_LowerLoop.Text = "Broken lower loops" Then
    tt(Space(iLM) & "     Writer may have something wrong with his legs.")
    
    ElseIf Cmb_LowerLoop.Text = "Whorl type incurve on the stem" Then
    tt(Space(iLM) & "     Shows sensitivity, points to some peculiarity or")
    tt(Space(iLM) & "eccentricity.")
    End If
    '---------------------------------------------------------
    
    '21.SIGNATURES
    tt(Space(iLM) & "SIGNATURES")
    
    Select Case Cmb_Signatures.Text
        Case "1.Absence of any fluorishes"
            tt(Space(iLM) & "Absence of any Fluorishes")
            tt(Space(iLM) & "     Modesty.")
        
        Case "2.Underlining, downward slanting strokes, not joined to the name"
            tt(Space(iLM) & "Underlining, downward slanting strokes, not joined to the name")
            tt(Space(iLM) & "     Strong but cautious nature")
        
        Case "3.Underlining, straight/curved stroke, joined to the name"
            tt(Space(iLM) & "Underlining, straight/curved stroke, joined to the name")
            tt(Space(iLM) & "     Resolution and a nature which is quick to take revenge.")
        
        Case "4.Underlining, straight/curved stroke not joined to the name"
            tt(Space(iLM) & "Underlining, straight/curved stroke not joined to the name")
            tt(Space(iLM) & "     Great strength of will.")
        
        Case "5.Underlining a stroke which curves back horizontally"
            tt(Space(iLM) & "Underlining a stroke which curves back horizontally")
            tt(Space(iLM) & "     Grudge bearing, unforgiving nature.")
        
        Case "6.Underlining a curved 'cock screw' flourish"
            tt(Space(iLM) & "Underlining a curved 'cock screw' flourish")
            tt(Space(iLM) & "     Cunning and dishonesty for opponents.")
        
        Case "7.Underlining wavy or curly somewhat horizontal line"
            tt(Space(iLM) & "     Company of criminals.")
        
        Case "8.Underlining or followed by a knotted lasso"
            tt(Space(iLM) & "     Shows skillfulness in the writer especially in manual work.")
        
        Case "9.Followed by a curved upward stroke"
            tt(Space(iLM) & "     Shows ambition in the writer and good humour.")
        
        Case "10.Followed by an almost vertical line"
            tt(Space(iLM) & "     Conceipt and spite.")
        
        Case "11.Followed by a downward stroke of more than 1 curve"
            tt(Space(iLM) & "Cheerfulness and good nature.")
        
        Case "12.Followed by a dog"
            tt(Space(iLM) & "     Prudence and self-consciousness.")
            
        Case "13.Followed by a hooked line"
            tt(Space(iLM) & "     Pugnacity.")
        
        Case "14.Followed by an angular backstroke"
            tt(Space(iLM) & "     Great physical energy, brusqueness.")
        
        Case "15.Covered with a surrounding stroke (oval like coverage)"
            tt(Space(iLM) & "     Secretiveness and wariness.")
        
        Case "16.Covered with many surrounding strokes (oval like coverage)"
            tt(Space(iLM) & "     Affectation, lack of consideration and disdainfulness.")
        
        Case "17.Covered with a curved and complicated flourish"
            tt(Space(iLM) & "     Deceiptfulness coupled with ability.")
        
        Case "18.Showing signs of retracing (overwriting/cutting)"
            tt(Space(iLM) & "     Nervousness and a wandering mind.")
        
        Case "19.Size larger than ordinary writing"
            tt(Space(iLM) & "     Confidence and forcefulness.")
        
        Case "20.Size smaller than ordinary writing"
            tt(Space(iLM) & "     Modesty and affectation.")
    End Select

    RichTextBox1_Default_Settings_and_Display()
'    Call rtb_Default_Settings_and_Display
End Sub


Private Sub Cmd_Print_Click() Handles Cmd_Print.Click
    RichTextBox1.Font = Nirmala.Ui.Theme.MonoBold
    PrintRTFWithMargins(RichTextBox1, 1, 1, 1, 1)
End Sub


Private Sub Form_Load() Handles Me.Load
    modTheme.ApplyTheme(Me)
    'A: Writing in General
    '1. Margins on paper while writing
    Cmb_Margins.Items.Add("Left margin very small or no left margin")
    Cmb_Margins.Items.Add("Left margin very wide")
    Cmb_Margins.Items.Add("Left margin increasing step by step per line")
    Cmb_Margins.Items.Add("Left margin decreasing step by step per line")
    Cmb_Margins.Items.Add("Left margin uneven and untidy")
    Cmb_Margins.Items.Add("Right margin very small or no right margin")
    Cmb_Margins.Items.Add("Right margin very wide")
    Cmb_Margins.Items.Add("Upper margin wide")
    Cmb_Margins.Items.Add("Upper margin narrow")
    Cmb_Margins.Items.Add("All margins normal")
    Cmb_Margins.Items.Add("All margins narrow")
    Cmb_Margins.Items.Add("All margins wide")
    Cmb_Margins.Items.Add("All margins like a picture frame")
    
    '2. SIZE OF WRIRING
    Cmb_Size.Items.Add("Large size")
    Cmb_Size.Items.Add("Small size")
    Cmb_Size.Items.Add("Medium size")
    
    '3. SLANT OR SLOPE OF WRITING
    Cmb_Slant.Items.Add("Left slant of writing")
    Cmb_Slant.Items.Add("Right slant of writing")
    Cmb_Slant.Items.Add("Varying slant of writing")
    Cmb_Slant.Items.Add("Vertical or upright slant of writing")
    Cmb_Slant.Items.Add("Exaggerated (Abnormal) left or right slant of writing")
    
    '4. REGULARITY IN WRITING
    Cmb_Regularity.Items.Add("Regular pattern")
    Cmb_Regularity.Items.Add("Irregular pattern")
    
    '5.LEGIBILITY OF WRITING
    Cmb_Legibility.Items.Add("Plain writing (without flourishes & legible)")
    Cmb_Legibility.Items.Add("Illegible but neat")
    Cmb_Legibility.Items.Add("Illegible and untidy")
    Cmb_Legibility.Items.Add("Uselss flourishes")
    
    '6. PRESSURE WHILE WRITING
    Cmb_Pressure.Items.Add("Heavy Pressure while Writing")
    Cmb_Pressure.Items.Add("Light Pressure while Writing")
    
    '7. ZONES OF WRITING
    Cmb_Zones.Items.Add("1.Upper, Middle & Lower - all zones Equal")
    Cmb_Zones.Items.Add("2.Upper Large, Middle & Lower Small")
    Cmb_Zones.Items.Add("3.Upper Large, Middle Small & Lower Large")
    Cmb_Zones.Items.Add("4.Upper Small, Middle Average & Lower Large")
    Cmb_Zones.Items.Add("5.Upper Small, Middle Large & Lower Large")
    Cmb_Zones.Items.Add("6.Upper Large, Middle Large & Lower Small")
    Cmb_Zones.Items.Add("7.Upper Small, Middle Large & Lower Small")
    
    '8.DOMINATING ZONE - UPPER, MIDDLE OR LOWER
    Cmb_ZoneDominating.Items.Add("1.Dominating Upper Zone")
    Cmb_ZoneDominating.Items.Add("2.Dominating Middle Zone")
    Cmb_ZoneDominating.Items.Add("3.Dominating Lower Zone")
    
    '9 LINES
    Cmb_Lines.Items.Add("1.Text increasing as we read on (beginning-end)")
    Cmb_Lines.Items.Add("2.Text decreasing as we read on (beginning-end)")
    Cmb_Lines.Items.Add("3.Text equal in size in a line (beginning to end)")
    
    '10.LINE DIRECTION (RISING, FALLING ETC.)
    Cmb_LineDirection.Items.Add("1.Downward slope of lines")
    Cmb_LineDirection.Items.Add("2.Upward slope of lines")
    Cmb_LineDirection.Items.Add("3.Concave lines")
    Cmb_LineDirection.Items.Add("4.Convex lines")
    Cmb_LineDirection.Items.Add("5.Horizontal lines")
    
    '11.SPACE BETWEEN LINES
    Cmb_LinesSpace.Items.Add("1.Wide space between the lines")
    Cmb_LinesSpace.Items.Add("2.Narrow space between the lines")
    Cmb_LinesSpace.Items.Add("3.Well/Equal space between the lines")
    Cmb_LinesSpace.Items.Add("4.Unequal space between the lines")
    
    '12.WIDTH IN WORDS
    Cmb_WidthWords.Items.Add("Wide word spacing")
    Cmb_WidthWords.Items.Add("Narrow word spacing")
    
    '13.TERMINAL OF WORDS
    Cmb_TerminalOfWords.Items.Add("Ascending terminal of words")
    Cmb_TerminalOfWords.Items.Add("Descending terminal of words")
    Cmb_TerminalOfWords.Items.Add("Horizontal (without hook) terminal of words")
    Cmb_TerminalOfWords.Items.Add("Horizontal (with hook) terminal of words")
    Cmb_TerminalOfWords.Items.Add("Short (Narrower) terminal of words")
    Cmb_TerminalOfWords.Items.Add("Enlarged terminal of words")
    Cmb_TerminalOfWords.Items.Add("Heavy pressure on terminal of words")
    Cmb_TerminalOfWords.Items.Add("Ending of words with curved line")
    Cmb_TerminalOfWords.Items.Add("Graceful ending of words")
    Cmb_TerminalOfWords.Items.Add("Terminal of words turning back")
    
    '14.WRITING LETTERS THIN OR THICK (USES FINE OR BOLD NIB)
    Cmb_ThinThickWords.Items.Add("Thin strokes (clearly marked - threaded are illegible)")
    Cmb_ThinThickWords.Items.Add("Thick strokes (brush like)")
    Cmb_ThinThickWords.Items.Add("Threadlike writing (strokes)")
    
    '15.WIDTH BETWEEN LETTERS
    Cmb_WidthOfLetters.Items.Add("Narrow width between letters")
    Cmb_WidthOfLetters.Items.Add("Broad width between letters")
    Cmb_WidthOfLetters.Items.Add("Normal width between letters")
    
    '16.JOINING BETWEEN LETTERS
    Cmb_JoiningLetters.Items.Add("Disconnected letters")
    Cmb_JoiningLetters.Items.Add("Connected letters")
    Cmb_JoiningLetters.Items.Add("Gap between 1st & following letters")
    Cmb_JoiningLetters.Items.Add("Gaps with regularity after every 3-4 letters")
    
    '17.FORMS OF LETTERS
    Cmb_FormsOfLetters.Items.Add("Angular form of letters")
    Cmb_FormsOfLetters.Items.Add("Arcades form of letters")
    Cmb_FormsOfLetters.Items.Add("Garlands form of letters")
    Cmb_FormsOfLetters.Items.Add("Round form of letters")
    
    '18.TYPES OF LOOPS
    Cmb_TypeOfLoops.Items.Add("Compressed lower part of loop")
    Cmb_TypeOfLoops.Items.Add("Inflated lower part of loop")
    
    '19.TYPES OF UPPER LOOP
    Cmb_LoopUpper.Items.Add("Inflated loops above the line")
    Cmb_LoopUpper.Items.Add("High upper loops (as in k, h, l)")
    Cmb_LoopUpper.Items.Add("Compressed upper loops (as in k, h, l)")
    Cmb_LoopUpper.Items.Add("Elimination of initial stroke on the loop")
    Cmb_LoopUpper.Items.Add("Broken upper loop")
    
    '20.TYPES OF LOWER LOOP
    Cmb_LowerLoop.Items.Add("Inflated lower loops")
    Cmb_LowerLoop.Items.Add("No lower loops")
    Cmb_LowerLoop.Items.Add("Short ineffectual lower loops")
    Cmb_LowerLoop.Items.Add("Angular lower loops")
    Cmb_LowerLoop.Items.Add("Rightward turn on a down stroke")
    Cmb_LowerLoop.Items.Add("Double loop in the lower part")
    Cmb_LowerLoop.Items.Add("Return stroke to the left on the lower part")
    Cmb_LowerLoop.Items.Add("Broken lower loops")
    Cmb_LowerLoop.Items.Add("Whorl type incurve on the stem")
    
    '21.SIGNATURES
    Cmb_Signatures.Items.Add("1.Absence of any fluorishes")
    Cmb_Signatures.Items.Add("2.Underlining, downward slanting strokes, not joined to the name")
    Cmb_Signatures.Items.Add("3.Underlining, straight/curved stroke, joined to the name")
    Cmb_Signatures.Items.Add("4.Underlining, straight/curved stroke not joined to the name")
    Cmb_Signatures.Items.Add("5.Underlining a stroke which curves back horizontally")
    Cmb_Signatures.Items.Add("6.Underlining a curved 'cock screw' flourish")
    Cmb_Signatures.Items.Add("7.Underlining wavy or curly somewhat horizontal line")
    Cmb_Signatures.Items.Add("8.Underlining or followed by a knotted lasso")
    Cmb_Signatures.Items.Add("9.Followed by a curved upward stroke")
    Cmb_Signatures.Items.Add("10.Followed by an almost vertical line")
    Cmb_Signatures.Items.Add("11.Followed by a downward stroke of more than 1 curve")
    Cmb_Signatures.Items.Add("12.Followed by a dog")
    Cmb_Signatures.Items.Add("13.Followed by a hooked line")
    Cmb_Signatures.Items.Add("14.Followed by an angular backstroke")
    Cmb_Signatures.Items.Add("15.Covered with a surrounding stroke (oval like coverage)")
    Cmb_Signatures.Items.Add("16.Covered with many surrounding strokes (oval like coverage)")
    Cmb_Signatures.Items.Add("17.Covered with a curved and complicated flourish")
    Cmb_Signatures.Items.Add("18.Showing signs of retracing (overwriting/cutting)")
    Cmb_Signatures.Items.Add("19.Size larger than ordinary writing")
    Cmb_Signatures.Items.Add("20.Size smaller than ordinary writing")
    ArrangeUi()
End Sub

Private Sub ArrangeUi()
    ' Screen: Graphology. The dropdown text is what the reading compares. Do not rename those strings.
    Dim scroll As New Panel With {.Dock = DockStyle.Fill, .AutoScroll = True, .BackColor = Nirmala.Ui.Theme.Window}
    Dim page As New Nirmala.Ui.FormGrid()
    page.BackColor = Nirmala.Ui.Theme.Window
    page.Padding = New Padding(Nirmala.Ui.Theme.Px(Me, Nirmala.Ui.Theme.PagePadding))
    Head(Lbl_Graphology, True)
    page.Place(Lbl_Graphology, 12)
    Head(Lbl_Writing_in_General, False)
    page.Place(Lbl_Writing_in_General, 12)
    PlaceChoice(page, Cmb_Margins)
    PlaceChoice(page, Cmb_Size)
    PlaceChoice(page, Cmb_Slant)
    PlaceChoice(page, Cmb_Regularity)
    PlaceChoice(page, Cmb_Legibility)
    PlaceChoice(page, Cmb_Pressure)
    Head(Lbl_Lines, False)
    page.Place(Lbl_Lines, 12)
    PlaceChoice(page, Cmb_Zones)
    PlaceChoice(page, Cmb_ZoneDominating)
    PlaceChoice(page, Cmb_Lines)
    PlaceChoice(page, Cmb_LineDirection)
    PlaceChoice(page, Cmb_LinesSpace)
    Head(Lbl_Words, False)
    page.Place(Lbl_Words, 12)
    PlaceChoice(page, Cmb_WidthWords)
    PlaceChoice(page, Cmb_TerminalOfWords)
    PlaceChoice(page, Cmb_ThinThickWords)
    Head(Lbl_Letters, False)
    page.Place(Lbl_Letters, 12)
    PlaceChoice(page, Cmb_WidthOfLetters)
    PlaceChoice(page, Cmb_JoiningLetters)
    PlaceChoice(page, Cmb_FormsOfLetters)
    Head(Lbl_Loops, False)
    page.Place(Lbl_Loops, 12)
    PlaceChoice(page, Cmb_TypeOfLoops)
    PlaceChoice(page, Cmb_LoopUpper)
    PlaceChoice(page, Cmb_LowerLoop)
    PlaceChoice(page, Cmb_Signatures)
    Dim bar As New FlowLayoutPanel With {.AutoSize = True, .WrapContents = False, .BackColor = Nirmala.Ui.Theme.Window, .Margin = Padding.Empty}
    StyleButton(Cmd_Cancel, False)
    StyleButton(Cmd_Print, False)
    StyleButton(Cmd_OK, True)
    bar.Controls.Add(Cmd_Cancel)
    bar.Controls.Add(Cmd_Print)
    bar.Controls.Add(Cmd_OK)
    page.Place(bar, 12)
    RichTextBox1.Font = Nirmala.Ui.Theme.Mono
    RichTextBox1.BorderStyle = BorderStyle.None
    RichTextBox1.ScrollBars = RichTextBoxScrollBars.None
    RichTextBox1.BackColor = Nirmala.Ui.Theme.Window
    RichTextBox1.ForeColor = Nirmala.Ui.Theme.BodyText
    RichTextBox1.Height = Nirmala.Ui.Theme.Px(Me, 160)
    page.Place(RichTextBox1, 12)
    scroll.Controls.Add(page)
    Controls.Add(scroll)
    Me.CancelButton = Cmd_Cancel
End Sub

Private Sub Head(label As Label, pageTitle As Boolean)
    label.AutoSize = True
    label.Font = If(pageTitle, Nirmala.Ui.Theme.PageTitle, Nirmala.Ui.Theme.SectionTitle)
    label.ForeColor = Nirmala.Ui.Theme.Heading
    label.Margin = New Padding(0, Nirmala.Ui.Theme.Px(Me, 8), 0, Nirmala.Ui.Theme.Px(Me, 4))
End Sub

Private Sub PlaceChoice(page As Nirmala.Ui.FormGrid, box As ComboBox)
    box.Font = Nirmala.Ui.Theme.Body
    box.Height = Nirmala.Ui.Theme.InputHeight
    box.Margin = Padding.Empty
    page.Place(box, 6)
End Sub

Private Sub StyleButton(button As Nirmala.Ui.ModernButton, primary As Boolean)
    button.Role = If(primary, Nirmala.Ui.ButtonRole.Primary, Nirmala.Ui.ButtonRole.Secondary)
    button.Height = Nirmala.Ui.Theme.ButtonHeight
    button.Width = Math.Max(96, 12 + button.Text.Length * 8)
End Sub

Private Sub Cmd_Cancel_Click() Handles Cmd_Cancel.Click
    ShowDataEntry()
    Me.Close()
End Sub


Public Sub RichTextBox1_Default_Settings_and_Display()
    
    'CompanyName and Title showing Sun Rise Time Muhurats or Desired Time Muhurtas
    Txt = Space(iLM) & "NIRMALA ASTROLOGY, 58-A/ST-3, SIDHU COLONY, BHADSON ROAD, PATIALA" & vbCrLf
    Txt = Txt & Space(iLM) & ("                 Contact: 2361787, 9855110123") & vbCrLf & vbCrLf
    
    Tx = Txt & Tx
    '-------------------------------------------------------------
    
    RichTextBox1.Text = Tx
    RichTextBox1.Font = Nirmala.Ui.Theme.Mono
    RichTextBox1.WordWrap = True
    Dim lines = Math.Max(8, Tx.Split({vbCrLf, vbLf}, StringSplitOptions.None).Length)
    RichTextBox1.Height = lines * RichTextBox1.Font.Height + Nirmala.Ui.Theme.Px(Me, 16)
    If RichTextBox1.Parent IsNot Nothing Then RichTextBox1.Parent.PerformLayout()
    RichTextBox1.Select(0, 0)
    Me.Show()
End Sub

    Private Sub ShowDataEntry()
        Dim entry = Application.OpenForms.OfType(Of aData_Entry)().FirstOrDefault()
        If entry Is Nothing Then
            entry = New aData_Entry()
            entry.MdiParent = Me.MdiParent
        End If
        entry.Show()
    End Sub
End Class