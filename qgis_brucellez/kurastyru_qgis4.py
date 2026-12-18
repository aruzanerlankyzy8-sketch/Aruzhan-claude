import sys, csv
from qgis.core import *
from qgis.PyQt.QtCore import Qt
from qgis.PyQt.QtGui import QColor, QFont

GP, OUT = sys.argv[1], sys.argv[2]   # base gpkg, output folder
app = QgsApplication([], False); app.initQgis()
print(Qgis.version())

# Illustrative (approximate) brucellosis cases by region, 2021 boundaries
CASES = {"Ақмола облысы": 25, "Ақтөбе облысы": 45, "Алматы облысы": 120, "Атырау облысы": 35,
         "Батыс Қазақстан облысы": 40, "Жамбыл облысы": 160, "Қарағанды облысы": 50, "Қостанай облысы": 20,
         "Қызылорда облысы": 55, "Маңғыстау облысы": 20, "Павлодар облысы": 18,
         "Солтүстік Қазақстан облысы": 12, "Түркістан облысы және Шымкент қ.": 210,
         "Шығыс Қазақстан облысы": 70, "Астана қ.": 10, "Алматы қ.": 15}
TOTAL = sum(CASES.values())

base = QgsVectorLayer(GP + "|layername=tuberkulez_2021", "b", "ogr")
q = lambda s: "'" + str(s).replace("'", "''") + "'"
rows, table = [], []
for f in base.getFeatures():
    n, pop = f["oblys"], f["halyk_myn"]
    c = CASES[n]; sh = round(c / TOTAL * 100, 1); rt = round(c / (pop * 1000) * 1e5, 1)
    table.append([n, pop, c, rt, sh])
    wkt = QgsGeometry(f.geometry()).simplify(0.01).asWkt(3)
    rows.append(f"SELECT {q(n)} AS oblys, {pop} AS halyk_myn, {c} AS jagdai_sany, {rt} AS jiilik_100k, "
                f"{sh} AS ulesi_pct, ST_GeomFromText({q(wkt)},4326) AS geometry")
with open(f"{OUT}/brucellez_2021.csv", "w", newline="", encoding="utf-8") as fh:
    w = csv.writer(fh); w.writerow(["oblys", "halyk_myn", "jagdai_sany", "jiilik_100k", "ulesi_pct"]); w.writerows(table)

d = QgsVirtualLayerDefinition(); d.setQuery(" UNION ALL ".join(rows))
d.setGeometryField("geometry"); d.setGeometryWkbType(Qgis.WkbType.MultiPolygon); d.setGeometrySrid(4326)
lyr = QgsVectorLayer(d.toString(), "Бруцеллез, үлесі (%)", "virtual")
assert lyr.isValid() and lyr.featureCount() == 16

proj = QgsProject.instance()
crs = QgsCoordinateReferenceSystem("EPSG:32642"); proj.setCrs(crs)
proj.setTitle("Бруцеллездің облыстар бойынша таралуы")

classes = [(0, 3.0, "3 %-ға дейін", "#edf8b1"), (3.0, 5.0, "3,1 – 5 %", "#a1dab4"),
           (5.0, 10.0, "5,1 – 10 %", "#41b6c4"), (10.0, 15.0, "10,1 – 15 %", "#2c7fb8"),
           (15.0, 100, "15 %-дан жоғары", "#253494")]
ranges = [QgsRendererRange(lo, hi, QgsFillSymbol.createSimple(
    {"color": col, "outline_color": "#3d3d3d", "outline_width": "0.3"}), lab) for lo, hi, lab, col in classes]
lyr.setRenderer(QgsGraduatedSymbolRenderer("ulesi_pct", ranges))

def tfmt(size, bold=False, color="#111111"):
    t = QgsTextFormat(); f = QFont("Arial"); f.setBold(bold); t.setFont(f)
    if bold: t.setNamedStyle("Bold")
    t.setSize(size); t.setColor(QColor(color)); return t

pal = QgsPalLayerSettings()
pal.fieldName = ("CASE WHEN \"oblys\" LIKE 'Түркістан%' THEN 'Түркістан обл.\\n+ Шымкент қ.' "
                 "ELSE replace(\"oblys\", ' облысы', '') END || '\\n' || format_number(\"ulesi_pct\", 1) || ' %'")
pal.isExpression = True
pal.placement = Qgis.LabelPlacement.OverPoint
pal.displayAll = True
# dark classes get white text
pal.dataDefinedProperties().setProperty(QgsPalLayerSettings.Property.Color,
    QgsProperty.fromExpression("CASE WHEN \"ulesi_pct\" > 10 THEN '#ffffff' ELSE '#111111' END"))
pal.dataDefinedProperties().setProperty(QgsPalLayerSettings.Property.BufferColor,
    QgsProperty.fromExpression("CASE WHEN \"ulesi_pct\" > 10 THEN '#1b2a6b' ELSE '#ffffff' END"))
tf = tfmt(8, True)
b = QgsTextBufferSettings(); b.setEnabled(True); b.setSize(0.9); b.setOpacity(0.85); b.setColor(QColor("white"))
tf.setBuffer(b); pal.setFormat(tf)
lyr.setLabeling(QgsVectorLayerSimpleLabeling(pal)); lyr.setLabelsEnabled(True)
proj.addMapLayer(lyr)

# extent in project CRS
ct = QgsCoordinateTransform(lyr.crs(), crs, proj); ext = QgsRectangle(); ext.setMinimal()
for f in lyr.getFeatures():
    g = QgsGeometry(f.geometry()); g.transform(ct); ext.combineExtentWith(g.boundingBox())

# ---------- layout ----------
MM = Qgis.LayoutUnit.Millimeters
lay = QgsPrintLayout(proj); lay.initializeDefaults(); lay.setName("Бруцеллез картасы")
lay.pageCollection().page(0).setPageSize("A4", QgsLayoutItemPage.Orientation.Landscape)

def label(text, x, y, w, h, size, bold=False, align=Qt.AlignmentFlag.AlignLeft, color="#111111"):
    it = QgsLayoutItemLabel(lay); it.setText(text); it.setTextFormat(tfmt(size, bold, color)); it.setHAlign(align)
    lay.addLayoutItem(it); it.attemptMove(QgsLayoutPoint(x, y, MM)); it.attemptResize(QgsLayoutSize(w, h, MM))

label("Қазақстан облыстары бойынша бруцеллездің таралуы", 10, 6, 277, 10, 18, True, Qt.AlignmentFlag.AlignHCenter)
label("Адамдар арасында жаңадан тіркелген жағдайлардың облыстар арасындағы үлесі, % (2021 ж., 2021 жылғы шекаралар)",
      10, 15, 277, 7, 10, False, Qt.AlignmentFlag.AlignHCenter, "#333333")

mp = QgsLayoutItemMap(lay); mp.setLayers([lyr]); mp.setCrs(crs)
lay.addLayoutItem(mp); mp.attemptMove(QgsLayoutPoint(8, 24, MM)); mp.attemptResize(QgsLayoutSize(190, 160, MM))
e2 = QgsRectangle(ext); e2.scale(1.04); mp.zoomToExtent(e2)
mp.setFrameEnabled(True); mp.setBackgroundColor(QColor("#f3f8fb"))

leg = QgsLayoutItemLegend(lay); leg.setLinkedMap(mp); leg.setTitle("Үлесі, %"); leg.setAutoUpdateModel(False)
for nd in leg.model().rootGroup().findLayers():
    QgsLegendRenderer.setNodeLegendStyle(nd, Qgis.LegendComponent.Hidden)
leg.rstyle(Qgis.LegendComponent.Title).setTextFormat(tfmt(12, True))
leg.rstyle(Qgis.LegendComponent.SymbolLabel).setTextFormat(tfmt(9))
lay.addLayoutItem(leg); leg.attemptMove(QgsLayoutPoint(205, 25, MM))

sb = QgsLayoutItemScaleBar(lay); sb.setStyle("Single Box"); sb.setLinkedMap(mp)
sb.setUnits(Qgis.DistanceUnit.Kilometers); sb.setUnitLabel("км"); sb.setNumberOfSegments(3)
sb.setNumberOfSegmentsLeft(0); sb.setUnitsPerSegment(200); sb.setTextFormat(tfmt(8))
lay.addLayoutItem(sb); sb.attemptMove(QgsLayoutPoint(12, 168, MM))

na = QgsLayoutItemPicture(lay); na.setPicturePath(":/images/north_arrows/layout_default_north_arrow.svg")
lay.addLayoutItem(na); na.attemptMove(QgsLayoutPoint(184, 27, MM)); na.attemptResize(QgsLayoutSize(10, 14, MM))
na.setLinkedMap(mp)

tbl = QgsLayoutItemAttributeTable.create(lay); tbl.setVectorLayer(lyr)
cols = []
for fld, head, wdt in [("oblys", "Облыс / қала", 47), ("jagdai_sany", "Жағдай", 14),
                       ('format_number("ulesi_pct", 1)', "Үлесі, %", 15)]:
    c = QgsLayoutTableColumn(); c.setAttribute(fld); c.setHeading(head); c.setWidth(wdt); cols.append(c)
tbl.setColumns(cols)
sc = QgsLayoutTableColumn(); sc.setAttribute("ulesi_pct"); sc.setSortOrder(Qt.SortOrder.DescendingOrder)
tbl.setSortColumns([sc]); tbl.setMaximumNumberOfFeatures(20)
tbl.setHeaderTextFormat(tfmt(7, True)); tbl.setContentTextFormat(tfmt(7)); tbl.setCellMargin(0.8)
fr = QgsLayoutFrame(lay, tbl); fr.attemptResize(QgsLayoutSize(82, 100, MM)); fr.attemptMove(QgsLayoutPoint(205, 78, MM))
tbl.addFrame(fr)

label(f"Барлығы: {TOTAL} жағдай. Деректер — үлгі (шамамен алынған), нақты статистикамен ауыстырыңыз: "
      "stat.gov.kz, ҚР ДСМ. Шекаралар: Natural Earth.", 8, 188, 280, 10, 7.5, color="#444444")
lay.refresh(); proj.layoutManager().addLayout(lay)

ve = QgsRectangle(ext); ve.scale(1.08)
proj.viewSettings().setDefaultViewExtent(QgsReferencedRectangle(ve, crs))
path = f"{OUT}/BRUCELLEZ_KARTA_QGIS4.qgz"
print("write", proj.write(path))
s = QgsLayoutExporter.ImageExportSettings(); s.dpi = 150
print("png", QgsLayoutExporter(lay).exportToImage(f"{OUT}/brucellez_kartasy.png", s))
print("pdf", QgsLayoutExporter(lay).exportToPdf(f"{OUT}/brucellez_kartasy.pdf", QgsLayoutExporter.PdfExportSettings()))
