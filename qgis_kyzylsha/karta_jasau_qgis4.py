import sys, csv
from qgis.core import *
from qgis.PyQt.QtCore import Qt
from qgis.PyQt.QtGui import QColor, QFont

GP, OUT, CFG = sys.argv[1], sys.argv[2], sys.argv[3]
import json
C = json.load(open(CFG, encoding="utf-8"))
app = QgsApplication([], False); app.initQgis()
print(Qgis.version())

# Illustrative (approximate) brucellosis cases by region, 2021 boundaries
CASES = C["cases"]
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
with open(f"{OUT}/{C['slug']}.csv", "w", newline="", encoding="utf-8") as fh:
    w = csv.writer(fh); w.writerow(["oblys", "halyk_myn", "jagdai_sany", "jiilik_100k", "ulesi_pct"]); w.writerows(table)

d = QgsVirtualLayerDefinition(); d.setQuery(" UNION ALL ".join(rows))
d.setGeometryField("geometry"); d.setGeometryWkbType(Qgis.WkbType.MultiPolygon); d.setGeometrySrid(4326)
lyr = QgsVectorLayer(d.toString(), C["name"] + ", үлесі (%)", "virtual")
assert lyr.isValid() and lyr.featureCount() == 16

proj = QgsProject.instance()
crs = QgsCoordinateReferenceSystem("EPSG:32642"); proj.setCrs(crs)
proj.setTitle(C["title"])

classes = [tuple(x) for x in C["classes"]]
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
    QgsProperty.fromExpression("CASE WHEN \"ulesi_pct\" > 10 THEN '" + C["dark"] + "' ELSE '#ffffff' END"))
pal.dataDefinedProperties().setProperty(QgsPalLayerSettings.Property.OffsetXY,
    QgsProperty.fromExpression("CASE WHEN \"oblys\" = 'Астана қ.' THEN '9,4' WHEN \"oblys\" = 'Ақмола облысы' THEN '-4,-3' WHEN \"oblys\" = 'Алматы қ.' THEN '-3,5' ELSE '0,0' END"))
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
lay = QgsPrintLayout(proj); lay.initializeDefaults(); lay.setName(C["name"] + " картасы")
lay.pageCollection().page(0).setPageSize("A4", QgsLayoutItemPage.Orientation.Landscape)

def label(text, x, y, w, h, size, bold=False, align=Qt.AlignmentFlag.AlignLeft, color="#111111"):
    it = QgsLayoutItemLabel(lay); it.setText(text); it.setTextFormat(tfmt(size, bold, color)); it.setHAlign(align)
    lay.addLayoutItem(it); it.attemptMove(QgsLayoutPoint(x, y, MM)); it.attemptResize(QgsLayoutSize(w, h, MM))

label(C["heading"], 10, 6, 277, 10, 18, True, Qt.AlignmentFlag.AlignHCenter)
label(C["subtitle"],
      10, 15, 277, 7, 10, False, Qt.AlignmentFlag.AlignHCenter, "#333333")

mp = QgsLayoutItemMap(lay); mp.setLayers([lyr]); mp.setCrs(crs)
lay.addLayoutItem(mp); mp.attemptMove(QgsLayoutPoint(8, 24, MM)); mp.attemptResize(QgsLayoutSize(190, 160, MM))
e2 = QgsRectangle(ext); e2.scale(1.04); mp.zoomToExtent(e2)
mp.setFrameEnabled(True); mp.setBackgroundColor(QColor(C["sea"]))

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
path = f"{OUT}/{C['file']}.qgz"
print("write", proj.write(path))
s = QgsLayoutExporter.ImageExportSettings(); s.dpi = 150
print("png", QgsLayoutExporter(lay).exportToImage(f"{OUT}/{C['slug']}_kartasy.png", s))
print("pdf", QgsLayoutExporter(lay).exportToPdf(f"{OUT}/{C['slug']}_kartasy.pdf", QgsLayoutExporter.PdfExportSettings()))
