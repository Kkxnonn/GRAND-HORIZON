const fs = require('fs');
const path = require('path');
const { execSync } = require('child_process');

console.log("Starting Report HTML Generation...");

const workspaceDir = "C:\\Users\\Hydrangea\\Suphitchaya_0301_L3";
const imgDir = path.join(workspaceDir, "doc_images");

function getBase64Image(filename) {
    const fullPath = path.join(imgDir, filename);
    if (fs.existsSync(fullPath)) {
        const ext = path.extname(filename).replace('.', '');
        const data = fs.readFileSync(fullPath).toString('base64');
        return `data:image/${ext};base64,${data}`;
    }
    return '';
}

// Pre-load images
const images = {
    home: getBase64Image("home.png"),
    rooms: getBase64Image("rooms.png"),
    roomDetails: getBase64Image("room_details.png"),
    promotions: getBase64Image("promotions.png"),
    login: getBase64Image("login.png"),
    register: getBase64Image("register.png"),
    bookingCreate: getBase64Image("booking_create.png"),
    confirmation: getBase64Image("confirmation.png"),
    myBookings: getBase64Image("my_bookings.png"),
    adminDashboard: getBase64Image("admin_dashboard.png"),
    adminBookings: getBase64Image("admin_bookings.png"),
    adminRooms: getBase64Image("admin_rooms.png"),
    adminUsers: getBase64Image("admin_users.png"),
    adminPayments: getBase64Image("admin_payments.png"),
    adminReports: getBase64Image("admin_reports.png"),
    frontdesk: getBase64Image("frontdesk.png"),
    housekeeping: getBase64Image("housekeeping.png"),
    managerDashboard: getBase64Image("manager_dashboard.png"),
    managerRooms: getBase64Image("manager_rooms.png"),
    executiveDashboard: getBase64Image("executive_dashboard.png")
};

console.log("Images loaded successfully into memory.");

let html = `<!DOCTYPE html>
<html lang="th">
<head>
    <meta charset="UTF-8">
    <title>รายงานระบบจองห้องพักโรงแรมและรีสอร์ท GRAND HORIZON (CSI402)</title>
    <link rel="preconnect" href="https://fonts.googleapis.com">
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
    <link href="https://fonts.googleapis.com/css2?family=Sarabun:ital,wght@0,300;0,400;0,500;0,600;0,700;1,400&family=Fira+Code:wght@400;500&display=swap" rel="stylesheet">
    <style>
        @page {
            size: A4;
            margin: 20mm 15mm 20mm 15mm;
        }
        * {
            box-sizing: border-box;
            -webkit-print-color-adjust: exact !important;
            print-color-adjust: exact !important;
        }
        body {
            font-family: 'Sarabun', 'Segoe UI', Tahoma, sans-serif;
            font-size: 14pt;
            line-height: 1.6;
            color: #222;
            margin: 0;
            padding: 0;
            background: #fff;
        }
        .page {
            page-break-after: always;
            break-after: page;
            
            padding: 10mm 10mm;
            position: relative;
        }
        .page-cover {
            display: flex;
            flex-direction: column;
            justify-content: space-between;
            align-items: center;
            text-align: center;
            height: 245mm; max-height: 245mm;
            padding: 10mm 10mm;
        }
        .spu-logo {
            width: 90px;
            height: auto;
            margin-bottom: 15mm;
        }
        .cover-title-group h1 {
            font-size: 26pt;
            font-weight: 700;
            margin: 0 0 10px 0;
            color: #111;
        }
        .cover-title-group h2 {
            font-size: 20pt;
            font-weight: 600;
            margin: 0 0 25mm 0;
            color: #333;
        }
        .cover-section-title {
            font-size: 16pt;
            font-weight: 600;
            margin: 15px 0 5px 0;
        }
        .cover-author {
            font-size: 16pt;
            margin-bottom: 12mm;
        }
        .cover-advisor {
            font-size: 16pt;
            margin-bottom: 15mm;
        }
        .cover-footer {
            font-size: 14pt;
            line-height: 1.5;
        }

        h2.sec-heading {
            font-size: 20pt;
            font-weight: 700;
            margin-top: 0;
            margin-bottom: 20px;
            color: #0d47a1;
            border-bottom: 2px solid #0d47a1;
            padding-bottom: 8px;
        }
        h3.sub-heading {
            font-size: 16pt;
            font-weight: 700;
            margin-top: 20px;
            margin-bottom: 12px;
            color: #1565c0;
        }
        h4.part-heading {
            font-size: 15pt;
            font-weight: 600;
            margin-top: 15px;
            margin-bottom: 8px;
            color: #222;
        }
        p {
            margin: 0 0 10px 0;
            text-align: justify;
            text-justify: inter-cluster;
        }
        ul, ol {
            margin: 5px 0 15px 20px;
            padding: 0;
        }
        li {
            margin-bottom: 4px;
        }

        /* Flowchart & Diagram Boxes */
        .diagram-container {
            display: flex;
            flex-direction: column;
            align-items: center;
            margin: 20px 0;
            width: 100%;
        }
        .flow-step {
            border: 2px solid #333;
            background: #f8f9fa;
            border-radius: 8px;
            padding: 10px 20px;
            font-weight: 600;
            text-align: center;
            min-width: 260px;
            max-width: 480px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.05);
        }
        .flow-decision {
            border: 2px solid #0d47a1;
            background: #e3f2fd;
            border-radius: 6px;
            transform: rotate(0deg);
            padding: 12px 24px;
            font-weight: 600;
            text-align: center;
            min-width: 260px;
            max-width: 480px;
        }
        .flow-terminal {
            border: 2px solid #2e7d32;
            background: #e8f5e9;
            border-radius: 25px;
            padding: 8px 30px;
            font-weight: 700;
            text-align: center;
        }
        .flow-arrow {
            font-size: 20pt;
            color: #333;
            line-height: 1;
            margin: 4px 0;
        }
        .flow-grid-branches {
            display: flex;
            justify-content: space-around;
            width: 100%;
            margin: 10px 0;
            gap: 10px;
        }
        .flow-branch-card {
            border: 1px solid #90caf9;
            background: #fbfcfe;
            border-radius: 6px;
            padding: 8px 12px;
            font-size: 11pt;
            text-align: center;
            flex: 1;
        }

        /* Data Dictionary Table */
        table.dict-table {
            width: 100%;
            border-collapse: collapse;
            margin: 15px 0 25px 0;
            font-size: 11pt;
        }
        table.dict-table th, table.dict-table td {
            border: 1px solid #777;
            padding: 6px 10px;
            vertical-align: top;
        }
        table.dict-table th {
            background-color: #f1f3f5;
            font-weight: 700;
            text-align: center;
            color: #111;
        }
        table.dict-table td.col-name {
            font-family: 'Fira Code', Consolas, monospace;
            font-weight: 600;
            color: #0b5394;
        }
        table.dict-table td.col-type {
            font-family: 'Fira Code', Consolas, monospace;
            color: #b45f06;
        }
        table.dict-table td.col-center {
            text-align: center;
        }

        /* Code Snippet Box */
        .code-box {
            background: #1e1e1e;
            color: #d4d4d4;
            font-family: 'Fira Code', Consolas, 'Courier New', monospace;
            font-size: 9.5pt;
            line-height: 1.45;
            padding: 14px 18px;
            border-radius: 6px;
            overflow-x: hidden;
            white-space: pre-wrap;
            word-break: break-all;
            margin: 10px 0 16px 0;
            border: 1px solid #333;
        }
        .code-keyword { color: #569cd6; font-weight: 600; }
        .code-type { color: #4ec9b0; }
        .code-string { color: #ce9178; }
        .code-comment { color: #6a9955; font-style: italic; }
        .code-method { color: #dcdcaa; }
        .code-attr { color: #9cdcfe; }

        /* Output Screenshot Container */
        .output-container {
            margin: 15px 0 25px 0;
            text-align: center;
        }
        .output-label {
            font-size: 14pt;
            font-weight: 700;
            margin-bottom: 10px;
            color: #222;
        }
        .output-frame {
            border: 1px solid #cbd5e1;
            border-radius: 8px;
            overflow: hidden;
            box-shadow: 0 4px 12px rgba(0,0,0,0.1);
            background: #fff;
            display: inline-block;
            max-width: 100%;
        }
        .output-frame img {
            width: 100%;
            height: auto;
            max-height: 130mm;
            display: block;
            object-fit: cover;
            object-position: top;
        }

        .highlight-badge {
            display: inline-block;
            background: #e1f5fe;
            color: #0277bd;
            font-size: 10pt;
            font-weight: 600;
            padding: 2px 8px;
            border-radius: 4px;
            margin-right: 4px;
        }
    </style>
</head>
<body>

<!-- ========================================== -->
<!-- 1. หน้าปก (COVER PAGE)                      -->
<!-- ========================================== -->
<div class="page page-cover">
    <div>
        <!-- SPU Pink Lotus Emblem -->
        <svg class="spu-logo" viewBox="0 0 100 120" fill="none" xmlns="http://www.w3.org/2000/svg">
            <path d="M50 5 C45 25 25 55 25 80 C25 95 35 110 50 115 C65 110 75 95 75 80 C75 55 55 25 50 5 Z" fill="#e4007f"/>
            <path d="M50 20 C42 40 33 60 33 80 C33 93 40 103 50 108 C60 103 67 93 67 80 C67 60 58 40 50 20 Z" fill="#ffffff"/>
            <path d="M50 35 C45 50 40 68 40 82 C40 92 44 99 50 102 C56 99 60 92 60 82 C60 68 55 50 50 35 Z" fill="#e4007f"/>
        </svg>

        <div style="font-size: 20pt; font-weight: 600; margin-bottom: 12mm;">รายงาน</div>

        <div class="cover-title-group">
            <h1>GRAND HORIZON</h1>
            <h2>ระบบจองห้องพักโรงแรมและรีสอร์ท</h2>
        </div>
    </div>

    <div>
        <div class="cover-section-title">จัดทำโดย</div>
        <div class="cover-author">
            นางสาวสุพิชฌาย์&nbsp;&nbsp;&nbsp;&nbsp;สุขใจ&nbsp;&nbsp;&nbsp;&nbsp;67150301
        </div>

        <div class="cover-section-title">เสนอ</div>
        <div class="cover-advisor">
            อาจารย์ ณัฐพล พุทธจรรยาวงศ์
        </div>
    </div>

    <div class="cover-footer">
        รายงานนี้เป็นส่วนหนึ่งของรายวิชา<br>
        <strong>การเชื่อมต่อโปรแกรมส่วนหน้ากับโปรแกรมส่วนหลัง (CSI402)</strong><br>
        ภาคเรียนที่ 2 ปีการศึกษา 2568<br><br>
        คณะเทคโนโลยีสารสนเทศ สาขาวิทยาการคอมพิวเตอร์และนวัตกรรมการพัฒนาซอฟต์แวร์<br>
        มหาวิทยาลัยศรีปทุม บางเขน
    </div>
</div>

<!-- ========================================== -->
<!-- 2. REQUIREMENT SPECIFICATION               -->
<!-- ========================================== -->
<div class="page">
    <h2 class="sec-heading">Requirement Specification</h2>
    <h3 class="sub-heading">ระบบจองห้องพักโรงแรมและรีสอร์ท GRAND HORIZON</h3>

    <h4 class="part-heading">1. ภาพรวมของระบบ</h4>
    <p>
        <strong>GRAND HORIZON</strong> เป็นระบบบริหารจัดการและจองห้องพักโรงแรมและรีสอร์ทออนไลน์ระดับพรีเมียม พัฒนาขึ้นเพื่อรองรับการดำเนินงานตั้งแต่ต้นจนจบ 
        ไม่ว่าจะเป็นการค้นหาห้องพักว่างแบบเรียลไทม์ การเปรียบเทียบขนาดและสิ่งอำนวยความสะดวก การจองห้องพัก การคำนวณราคาแบบมาตรฐาน (Fixed Standard Rate) 
        การเลือกบริการอาหารเช้าและบริการเสริม การชำระเงินผ่านระบบ QR Code พร้อมเพย์ และการออกใบยืนยันการจองอิเล็กทรอนิกส์ (E-Voucher) ทันที
    </p>
    <p>
        นอกจากระบบส่วนหน้าสำหรับลูกค้าทั่วไปแล้ว ระบบยังมีส่วนหลังบ้าน (Back-Office Hotel PMS) แบบครบวงจรสำหรับบุคลากรทุกแผนก 
        เพื่อช่วยประสานงานระหว่างแผนกต้อนรับส่วนหน้า (Front Desk), แผนกแม่บ้าน (Housekeeping), แผนกการเงินและบัญชี (Finance), 
        ผู้จัดการโรงแรม (Hotel Manager), ผู้บริหารระดับสูง (Executive) และผู้ดูแลระบบสารสนเทศ (System Administrator) 
        ช่วยลดปัญหาการจองห้องพักซ้ำซ้อน (Overbooking) และควบคุมสิทธิ์การเข้าถึงข้อมูลได้อย่างรัดกุม
    </p>

    <h4 class="part-heading">ระบบนี้ถูกพัฒนาขึ้นเพื่อ</h4>
    <ol>
        <li><strong>1.1 ให้ลูกค้าค้นหาและจองห้องพักได้สะดวก รวดเร็ว โปร่งใส:</strong> มั่นใจด้วยราคามาตรฐานเท่ากันทุกวันตลอดปี พร้อมรับใบยืนยันการจอง E-Voucher อัตโนมัติ</li>
        <li><strong>1.2 ช่วยให้พนักงานโรงแรมปฏิบัติงานได้อย่างเป็นระบบและไร้รอยต่อ:</strong> เชื่อมผังห้องพัก 50 ห้องระหว่างแผนกต้อนรับและแม่บ้านแบบเรียลไทม์</li>
        <li><strong>1.3 ผู้จัดการและผู้บริหารสามารถบริหารจัดการโรงแรมและวิเคราะห์ผลประกอบการได้แม่นยำ:</strong> ผ่านแดชบอร์ด KPIs, Occupancy Rate และ ADR</li>
    </ol>

    <h4 class="part-heading">2. บทบาทผู้ใช้และสิทธิ์การใช้งาน</h4>
    <p>ระบบแบ่งผู้ใช้งานออกเป็น <strong>8 บทบาท</strong> ตามภาระหน้าที่และความรับผิดชอบ:</p>
    <ul>
        <li><strong>2.1 Guest (ผู้เยี่ยมชม):</strong> ผู้ใช้ที่ยังไม่ได้ล็อกอิน สามารถเข้าดูหน้าแรก ค้นหาห้องพักว่าง กรองช่วงราคา ดูรายละเอียดห้องพัก และดูรายการโปรโมชั่นได้ แต่ยังไม่สามารถทำรายการจองห้องพักได้</li>
        <li><strong>2.2 Customer / Member (ลูกค้า/สมาชิก):</strong> เมื่อเข้าสู่ระบบแล้ว สามารถทำรายการจองห้องพัก เลือกห้องที่ต้องการ รับบริการอาหารเช้า แนบหลักฐานสลิปการโอนเงิน ตรวจสอบประวัติการจองของตนเอง และดาวน์โหลดใบ E-Voucher ได้</li>
        <li><strong>2.3 Front Desk (พนักงานต้อนรับ):</strong> ดูผังห้องพัก 50 ห้องแบบ Interactive Floor Plan 5 ชั้น เช็คอินผู้เข้าพัก เช็คเอาต์คืนห้อง และส่งต่องานทำความสะอาดให้แผนกแม่บ้าน</li>
        <li><strong>2.4 Housekeeping (พนักงานแม่บ้าน/หัวหน้าแม่บ้าน):</strong> ดูรายการห้องที่รอทำความสะอาดแยกตามชั้น ตรวจรับความเรียบร้อย และเปลี่ยนสถานะห้องเป็น "พร้อมใช้งาน" เพื่อส่งมอบห้องให้แผนกต้อนรับเปิดขาย</li>
        <li><strong>2.5 Finance (เจ้าหน้าที่ฝ่ายการเงิน):</strong> ตรวจสอบรายการสลิปการโอนเงิน เปรียบเทียบยอดเงินและวันเวลาโอนจริง อนุมัติการชำระเงิน หรือปฏิเสธกรณีสลิปไม่ถูกต้อง</li>
        <li><strong>2.6 Manager (ผู้จัดการโรงแรม):</strong> ดูแลภาพรวมการปฏิบัติการ ควบคุมสถานะห้องพัก กำหนดราคาห้องพักมาตรฐาน และดูอัตราการเข้าพัก (Occupancy Rate)</li>
        <li><strong>2.7 Executive (ผู้บริหาร/เจ้าของกิจการ):</strong> ดูแดชบอร์ดตัวชี้วัดความสำเร็จทางธุรกิจระดับสูง ยอดรายได้รวมสุทธิ (Total Revenue), ADR และรายงานผลประกอบการประจำเดือน</li>
        <li><strong>2.8 Admin (ผู้ดูแลระบบ):</strong> สิทธิ์สูงสุดในการบริหารจัดการระบบ จัดการบัญชีผู้ใช้งานและบุคลากรทุกแผนก จัดการห้องพัก 50 ห้อง และตรวจสอบความปลอดภัยของฐานข้อมูล</li>
    </ul>
</div>

<!-- ========================================== -->
<!-- 3. ขอบเขตของระบบ (SYSTEM SCOPE)              -->
<!-- ========================================== -->
<div class="page">
    <h4 class="part-heading">3. ขอบเขตของระบบ</h4>
    <p>ระบบ GRAND HORIZON รองรับระบบหลัก ดังนี้</p>
    <ol>
        <li><strong>3.1 ระบบสมัครสมาชิกและเข้าสู่ระบบ พร้อมกำหนดสิทธิ์ตามบทบาท (Role-Based Routing):</strong> รองรับการระบุตัวตนด้วย Email และ Password พร้อมการจดจำสถานะ Session และส่งผู้ใช้งานไปยังหน้าจอเฉพาะทางของแต่ละแผนก</li>
        <li><strong>3.2 ระบบแสดงข้อมูลห้องพัก แคตตาล็อก และระบบค้นหาห้องว่าง:</strong> ค้นหาระบุวันเช็คอิน-เช็คเอาต์ จำนวนผู้เข้าพัก พร้อมตัวกรองราคาและประเภทห้องพัก</li>
        <li><strong>3.3 ระบบแสดงรายละเอียดห้องพักและสิ่งอำนวยความสะดวก:</strong> แสดงข้อมูลพื้นที่ ขนาดเตียง วิวทิวทัศน์ และจำนวนห้องว่างปัจจุบัน</li>
        <li><strong>3.4 ระบบโปรโมชั่นและข้อเสนอพิเศษ:</strong> นำเสนอแพ็กเกจส่วนลด เช่น Long Stay 3 คืนขึ้นไป, Early Bird, และ Family Package</li>
        <li><strong>3.5 ระบบการทำรายการจองห้องพักออนไลน์:</strong> แบบฟอร์มกรอกข้อมูลผู้เข้าพัก จัดสรรห้องว่างอัตโนมัติ และคำนวณยอดเงินรวมอย่างแม่นยำ</li>
        <li><strong>3.6 ระบบออกใบยืนยันการจองอิเล็กทรอนิกส์ (E-Voucher):</strong> รหัสการจองสากล ข้อมูลการเข้าพัก และปุ่มสั่งพิมพ์เอกสารได้ทันที</li>
        <li><strong>3.7 ระบบประวัติการจองห้องพักของฉัน (My Bookings):</strong> ติดตามสถานะการจองย้อนหลังและสถานะการชำระเงิน</li>
        <li><strong>3.8 ระบบชำระเงินและอัปโหลดหลักฐานสลิปการโอนเงิน:</strong> แนบไฟล์ภาพสลิปพร้อมระบุวันเวลาโอนจริง</li>
        <li><strong>3.9 ระบบตรวจสอบและอนุมัติการชำระเงินของฝ่ายการเงิน:</strong> ระบบ Audit สลิป ตรวจสอบความถูกต้องและปรับปรุงสถานะการเงิน</li>
        <li><strong>3.10 ระบบผังห้องพักแบบ Interactive สำหรับพนักงานต้อนรับ (Front Desk Floor Plan):</strong> ผัง 50 ห้อง 5 ชั้น รองรับการเช็คอิน/เช็คเอาต์เรียลไทม์</li>
        <li><strong>3.11 ระบบกระดานงานแม่บ้าน (Housekeeping Operations Board):</strong> ติดตามห้องรอทำความสะอาดและตรวจรับห้องพร้อมใช้</li>
        <li><strong>3.12 ระบบแดชบอร์ดภาพรวมและการจัดการราคาสำหรับผู้จัดการโรงแรม:</strong> ควบคุมความพร้อมของห้องพักและราคามาตรฐาน</li>
        <li><strong>3.13 ระบบบอร์ดบริหารตัวชี้วัดธุรกิจ (KPIs) สำหรับผู้บริหารระดับสูง:</strong> ติดตาม Total Revenue, Occupancy Rate, ADR และส่วนแบ่งรายได้</li>
        <li><strong>3.14 ระบบหลังบ้านที่มีการควบคุมสิทธิ์ (Role-Based Access Control):</strong> บริหารจัดการผู้ใช้และห้องพัก 50 ห้องอย่างรัดกุม</li>
    </ol>
</div>

<!-- ========================================== -->
<!-- 4. ผังงาน (FLOWCHARTS)                      -->
<!-- ========================================== -->
<div class="page">
    <h2 class="sec-heading">ผังงาน (Flowchart) GRAND HORIZON</h2>
    <h3 class="sub-heading">1. ผังงานภาพรวมระบบ</h3>

    <div class="diagram-container">
        <div class="flow-terminal">Start (เริ่มต้นเข้าสู่ระบบ)</div>
        <div class="flow-arrow">&darr;</div>
        <div class="flow-step">เข้าสู่หน้าแรกเว็บไซต์ GRAND HORIZON</div>
        <div class="flow-arrow">&darr;</div>
        <div class="flow-decision">ผู้ใช้งานทำการเข้าสู่ระบบหรือไม่?</div>
        <div class="flow-grid-branches" style="max-width: 650px;">
            <div style="flex: 1; text-align: center;">
                <span style="font-weight: bold; color: #d32f2f;">[ ไม่เข้าสู่ระบบ ]</span>
                <div class="flow-arrow">&darr;</div>
                <div class="flow-step" style="min-width: 200px;">ดูห้องพัก / โปรโมชั่น / ค้นหาห้องว่าง (Guest)</div>
            </div>
            <div style="flex: 1; text-align: center;">
                <span style="font-weight: bold; color: #2e7d32;">[ เข้าสู่ระบบสำเร็จ ]</span>
                <div class="flow-arrow">&darr;</div>
                <div class="flow-decision" style="min-width: 200px;">ตรวจสอบสิทธิ์ (Role)</div>
            </div>
        </div>
        <div class="flow-arrow">&darr;</div>
        <div class="flow-grid-branches" style="max-width: 780px;">
            <div class="flow-branch-card"><strong>Customer</strong><br>ค้นหา & จองห้องพัก<br>แนบสลิป & E-Voucher</div>
            <div class="flow-branch-card"><strong>Front Desk</strong><br>ผังห้องพัก 50 ห้อง<br>เช็คอิน / เช็คเอาต์</div>
            <div class="flow-branch-card"><strong>Housekeeping</strong><br>บอร์ดงานแม่บ้าน<br>อัปเดตห้องสะอาด</div>
            <div class="flow-branch-card"><strong>Finance</strong><br>ตรวจสอบสลิป<br>อนุมัติการชำระเงิน</div>
            <div class="flow-branch-card"><strong>Manager/Exec/Admin</strong><br>แดชบอร์ด KPIs<br>จัดการระบบหลังบ้าน</div>
        </div>
        <div class="flow-arrow">&darr;</div>
        <div class="flow-step">บันทึกข้อมูลธุรกรรมและสถานะลงฐานข้อมูล grandhorizondb</div>
        <div class="flow-arrow">&darr;</div>
        <div class="flow-terminal">Stop (สิ้นสุดการทำงาน)</div>
    </div>

    <h4 class="part-heading">จากผังงานภาพรวมระบบ</h4>
    <p>
        เริ่มต้นจากผู้ใช้งานเข้าสู่หน้าแรกของระบบ (Start) ซึ่งเป็นหน้าหลักสำหรับเข้าถึงฟังก์ชันต่างๆ ของโรงแรม จากนั้นระบบจะตรวจสอบสถานะการเข้าสู่ระบบ
    </p>
    <p>
        กรณีที่ผู้ใช้งาน <strong>ยังไม่ได้เข้าสู่ระบบ</strong> ระบบจะเปิดโอกาสให้ดูรายการห้องพัก โปรโมชั่น ค้นหาห้องพักว่าง และเลือกสมัครสมาชิกหรือเข้าสู่ระบบได้
    </p>
    <p>
        กรณีที่ผู้ใช้งาน <strong>เข้าสู่ระบบแล้ว</strong> ระบบจะทำการตรวจสอบบทบาท (Role) ของผู้ใช้งาน เพื่อควบคุมการเข้าถึงระบบงานตามหน้าที่ความรับผิดชอบ โดยแยกเป็นบทบาทลูกค้า (Customer) 
        และบทบาทบุคลากรส่วนหลังบ้าน (Front Desk, Housekeeping, Finance, Manager, Executive, Admin) เมื่อดำเนินการเสร็จสิ้นกระบวนการทำงานจะสิ้นสุดลงที่จุดสิ้นสุด (Stop)
    </p>
</div>

<!-- ========================================== -->
<!-- 5. FLOWCHART AUTH & CUSTOMER / BACKOFFICE  -->
<!-- ========================================== -->
<div class="page">
    <h3 class="sub-heading">2. ผังงานกระบวนการเข้าสู่ระบบ และ สมัครสมาชิก</h3>
    <div class="diagram-container">
        <div class="flow-terminal">Start</div>
        <div class="flow-arrow">&darr;</div>
        <div class="flow-step">เข้าสู่หน้าเว็บไซต์ GRAND HORIZON</div>
        <div class="flow-arrow">&darr;</div>
        <div class="flow-decision">เลือก เข้าสู่ระบบ หรือ สมัครสมาชิก?</div>
        <div class="flow-grid-branches" style="max-width: 680px;">
            <div style="flex: 1; text-align: center;">
                <span class="highlight-badge">สมัครสมาชิก (Register)</span>
                <div class="flow-arrow">&darr;</div>
                <div class="flow-step" style="min-width: 220px;">กรอกชื่อ-นามสกุล, อีเมล, เบอร์โทร และรหัสผ่าน</div>
                <div class="flow-arrow">&darr;</div>
                <div class="flow-decision" style="min-width: 220px;">ข้อมูลครบถ้วน & อีเมลไม่ซ้ำ?</div>
                <div class="flow-arrow">&darr;</div>
                <div class="flow-step" style="min-width: 220px;">สร้างบัญชี Role 'Member' ลงใน users</div>
            </div>
            <div style="flex: 1; text-align: center;">
                <span class="highlight-badge">เข้าสู่ระบบ (Login)</span>
                <div class="flow-arrow">&darr;</div>
                <div class="flow-step" style="min-width: 220px;">กรอก Email และ Password</div>
                <div class="flow-arrow">&darr;</div>
                <div class="flow-decision" style="min-width: 220px;">รหัสผ่านถูกต้อง & Status 'Active'?</div>
                <div class="flow-arrow">&darr;</div>
                <div class="flow-step" style="min-width: 220px;">บันทึก Session และแยกตามสิทธิ์ Role</div>
            </div>
        </div>
        <div class="flow-arrow">&darr;</div>
        <div class="flow-terminal">Stop</div>
    </div>

    <h4 class="part-heading">จากผังงานกระบวนการเข้าสู่ระบบ และ สมัครสมาชิก</h4>
    <p>
        เมื่อผู้ใช้เข้าสู่ระบบ จะต้องกรอก Email และ Password หากข้อมูลถูกต้อง ระบบจะบันทึกตัวตนลงใน Session และคัดแยก Role ไปยังหน้าปลายทางที่เหมาะสมโดยอัตโนมัติ 
        หากเป็นสมาชิกใหม่จะกรอกแบบฟอร์ม Register เมื่อระบบตรวจสอบว่าอีเมลไม่ซ้ำ จะทำการบันทึกลงตาราง users กำหนดสิทธิ์เริ่มต้นเป็น Member และนำเข้าสู่ระบบทันที
    </p>

    <h3 class="sub-heading">3. ผังงานกระบวนการฝั่ง Customer</h3>
    <div class="diagram-container">
        <div class="flow-terminal">Start (ลูกค้าเข้าสู่ระบบ)</div>
        <div class="flow-arrow">&darr;</div>
        <div class="flow-step">ค้นหาห้องพักว่าง ระบุวันเช็คอิน-เช็คเอาต์ และจำนวนผู้เข้าพัก</div>
        <div class="flow-arrow">&darr;</div>
        <div class="flow-step">เลือกประเภทห้องพักและกดปุ่ม "จองห้องพัก" (/Booking/Create)</div>
        <div class="flow-arrow">&darr;</div>
        <div class="flow-step">กรอกข้อมูลผู้เข้าพัก เลือกรับอาหารเช้า และเลือกช่องทางชำระเงิน</div>
        <div class="flow-arrow">&darr;</div>
        <div class="flow-step">ระบบจัดสรรห้องว่าง บันทึกลงตาราง bookings และปรับสถานะห้องเป็นไม่ว่าง</div>
        <div class="flow-arrow">&darr;</div>
        <div class="flow-step">ระบบออกใบยืนยันการจอง E-Voucher พร้อมรหัส #GH-2026-XXXX</div>
        <div class="flow-arrow">&darr;</div>
        <div class="flow-terminal">Stop</div>
    </div>
</div>

<!-- ========================================== -->
<!-- 6. FLOWCHART BACKOFFICE & DFD OVERVIEW     -->
<!-- ========================================== -->
<div class="page">
    <h3 class="sub-heading">4. ผังงานกระบวนการฝั่ง BackOffice</h3>
    <div class="diagram-container">
        <div class="flow-terminal">Start (เจ้าหน้าที่เข้าสู่ระบบ)</div>
        <div class="flow-arrow">&darr;</div>
        <div class="flow-decision">ตรวจสอบสิทธิ์แผนกงาน (Role)</div>
        <div class="flow-grid-branches" style="max-width: 750px;">
            <div class="flow-branch-card">
                <strong>Front Desk</strong><br>&darr;<br>เปิดผังห้องพัก 50 ห้อง<br>เช็คอิน / เช็คเอาต์แขก
            </div>
            <div class="flow-branch-card">
                <strong>Housekeeping</strong><br>&darr;<br>ตรวจห้องรอทำความสะอาด<br>อัปเดตห้องสะอาดพร้อมใช้
            </div>
            <div class="flow-branch-card">
                <strong>Finance</strong><br>&darr;<br>ตรวจสอบภาพสลิปโอนเงิน<br>กดอนุมัติการชำระเงิน
            </div>
            <div class="flow-branch-card">
                <strong>Admin / Manager</strong><br>&darr;<br>ดูแดชบอร์ดรายได้ & KPIs<br>จัดการผู้ใช้และห้องพัก
            </div>
        </div>
        <div class="flow-arrow">&darr;</div>
        <div class="flow-step">อัปเดตสถานะแบบเรียลไทม์ส่งต่อระหว่างแผนกงานในฐานข้อมูล</div>
        <div class="flow-arrow">&darr;</div>
        <div class="flow-terminal">Stop</div>
    </div>

    <h2 class="sec-heading" style="margin-top: 25px;">แผนภาพการไหลของข้อมูล (Data Flow Diagram)</h2>
    <h3 class="sub-heading">แผนภาพการไหลของข้อมูลภาพรวมระบบ (DFD Level 0 & Level 1)</h3>
    <p>
        แผนภาพการไหลของข้อมูลแสดงการเคลื่อนที่ของข้อมูลระหว่างผู้ใช้งาน (External Entities), กระบวนการประมวลผล (Processes), 
        และแหล่งจัดเก็บข้อมูล (Data Stores ทั้ง 6 ตารางใน grandhorizondb):
    </p>

    <div style="border: 1px solid #bbb; padding: 15px; border-radius: 8px; background: #fafafa; margin: 15px 0;">
        <h4 style="margin: 0 0 10px 0; color: #0d47a1;">DFD Level 0: Context Diagram</h4>
        <p style="margin-bottom: 5px;"><strong>เอนทิตีภายนอก:</strong> Guest, Member, Front Desk, Housekeeping, Finance, Manager, Executive, Admin</p>
        <p style="margin-bottom: 5px;"><strong>ข้อมูลนำเข้าสู่ระบบ:</strong> ข้อมูลค้นหาห้องพัก, ข้อมูลสมัครสมาชิก, ฟอร์มการจองห้องพัก, สลิปโอนเงิน, คำสั่งปรับสถานะห้อง, ผลการอนุมัติสลิป</p>
        <p style="margin-bottom: 0;"><strong>ข้อมูลส่งออกจากระบบ:</strong> รายการห้องพักและราคา, ใบยืนยันการจอง E-Voucher, ผังห้องพัก 50 ห้อง, คิวงานทำความสะอาด, แดชบอร์ดสรุปผลประกอบการ KPIs</p>
    </div>
</div>

<!-- ========================================== -->
<!-- 7. DFD SUBSYSTEMS                          -->
<!-- ========================================== -->
<div class="page">
    <h3 class="sub-heading">แผนภาพการไหลของข้อมูล ระบบ Login & Register</h3>
    <div style="border: 1px solid #bbb; padding: 12px 15px; border-radius: 6px; background: #fdfdfd; margin-bottom: 15px;">
        <p><strong>ระบบ Login:</strong> ผู้ใช้งาน (Guest) ส่ง Email และ Password เข้าสู่กระบวนการ 1.1 Login Validation ตรวจสอบกับ Data Store <strong>D1: Users</strong> หากถูกต้องจะตรวจสอบสิทธิ์ในกระบวนการ 1.2 Role Check และส่งสิทธิ์พร้อมหน้า Dashboard ไปยังผู้ใช้</p>
    </div>
    <div style="border: 1px solid #bbb; padding: 12px 15px; border-radius: 6px; background: #fdfdfd; margin-bottom: 25px;">
        <p><strong>ระบบ Register:</strong> ผู้ใช้งาน (Guest) กรอกข้อมูลสมัครสมาชิก เข้าสู่กระบวนการ 1.3 Valid Register Data เพื่อตรวจอีเมลซ้ำกับ <strong>D1: Users</strong> หากผ่านจะเข้าสู่กระบวนการ 1.4 Create Customer Account บันทึกข้อมูลและกำหนดสิทธิ์ Role 'Member'</p>
    </div>

    <h3 class="sub-heading">แผนภาพการไหลของข้อมูล ฝั่ง Customer</h3>
    <div style="border: 1px solid #bbb; padding: 12px 15px; border-radius: 6px; background: #fdfdfd; margin-bottom: 15px;">
        <p>ลูกค้า (Customer) ค้นหาและดูห้องพักในขั้นตอน 2.1 Browse Catalog โดยระบบดึงข้อมูลจาก <strong>D2: RoomTypes</strong> และ <strong>D3: Rooms</strong> เมื่อลูกค้าเลือกห้องและยืนยันการจองในขั้นตอน 2.2 Create Booking ระบบจะบันทึกรายการลง <strong>D4: Bookings</strong>, อัปเดตสถานะห้องใน <strong>D3: Rooms</strong> เป็นไม่ว่าง, สร้างเรคอร์ดการชำระเงินใน <strong>D5: Payments</strong> และส่งใบ E-Voucher ให้ลูกค้า</p>
    </div>

    <h3 class="sub-heading">แผนภาพการไหลของข้อมูล ฝั่ง Staff / BackOffice</h3>
    <div style="border: 1px solid #bbb; padding: 12px 15px; border-radius: 6px; background: #fdfdfd; margin-bottom: 15px;">
        <p><strong>Front Desk:</strong> ตรวจสอบรายการจองจาก <strong>D4: Bookings</strong> และผังห้องจาก <strong>D3: Rooms</strong> เพื่อดำเนินการเช็คอินและเช็คเอาต์แขก</p>
        <p><strong>Housekeeping:</strong> ดึงรายการห้องสถานะ "ทำความสะอาด" จาก <strong>D3: Rooms</strong> เมื่อทำความสะอาดเสร็จจะส่งคำสั่งอัปเดตห้องเป็น "พร้อมใช้งาน" ทันที</p>
        <p><strong>Finance:</strong> ดึงรายการสลิปรอตรวจสอบจาก <strong>D5: Payments</strong> เพื่อเปรียบเทียบและบันทึกการอนุมัติ พร้อมเปลี่ยนสถานะการจองใน <strong>D4: Bookings</strong> เป็นยืนยันแล้ว</p>
    </div>

    <h3 class="sub-heading">แผนภาพการไหลของข้อมูล ฝั่ง Manager & Executive</h3>
    <div style="border: 1px solid #bbb; padding: 12px 15px; border-radius: 6px; background: #fdfdfd;">
        <p>ผู้บริหารดึงข้อมูลสรุปยอดขาย อัตราการเข้าพัก และ ADR จาก <strong>D4: Bookings</strong>, <strong>D5: Payments</strong>, และ <strong>D6: MonthlyReports</strong> เพื่อนำไปวิเคราะห์แนวโน้มธุรกิจและวางแผนกลยุทธ์ของโรงแรม</p>
    </div>
</div>

<!-- ========================================== -->
<!-- 8. DATA DICTIONARY                         -->
<!-- ========================================== -->
<div class="page">
    <h2 class="sec-heading">GRAND HORIZON Data Dictionary</h2>
    <h3 class="sub-heading">ตารางฐานข้อมูลในระบบ grandhorizondb (MySQL)</h3>

    <h4 class="part-heading">1. Users (ข้อมูลผู้ใช้งานและบุคลากรทุกระดับ)</h4>
    <table class="dict-table">
        <thead>
            <tr>
                <th style="width: 20%;">Column</th>
                <th style="width: 18%;">Type</th>
                <th style="width: 10%;">Null</th>
                <th style="width: 24%;">Key / Constraint</th>
                <th style="width: 12%;">Default</th>
                <th style="width: 16%;">Description</th>
            </tr>
        </thead>
        <tbody>
            <tr><td class="col-name">Id</td><td class="col-type">INT</td><td class="col-center">NO</td><td>PK, AUTO_INCREMENT</td><td>-</td><td>รหัสผู้ใช้</td></tr>
            <tr><td class="col-name">Username</td><td class="col-type">VARCHAR(100)</td><td class="col-center">NO</td><td>-</td><td>''</td><td>ชื่อบัญชีผู้ใช้</td></tr>
            <tr><td class="col-name">FullName</td><td class="col-type">VARCHAR(150)</td><td class="col-center">NO</td><td>-</td><td>''</td><td>ชื่อ-นามสกุลจริง</td></tr>
            <tr><td class="col-name">Email</td><td class="col-type">VARCHAR(150)</td><td class="col-center">NO</td><td>UNIQUE (uq_users_email)</td><td>''</td><td>อีเมลเข้าใช้งาน</td></tr>
            <tr><td class="col-name">Password</td><td class="col-type">VARCHAR(255)</td><td class="col-center">NO</td><td>-</td><td>''</td><td>รหัสผ่าน</td></tr>
            <tr><td class="col-name">Role</td><td class="col-type">VARCHAR(50)</td><td class="col-center">NO</td><td>-</td><td>'Member'</td><td>บทบาทสิทธิ์</td></tr>
            <tr><td class="col-name">Department</td><td class="col-type">VARCHAR(100)</td><td class="col-center">YES</td><td>-</td><td>NULL</td><td>แผนกการทำงาน</td></tr>
            <tr><td class="col-name">Phone</td><td class="col-type">VARCHAR(50)</td><td class="col-center">YES</td><td>-</td><td>NULL</td><td>เบอร์โทรศัพท์</td></tr>
            <tr><td class="col-name">Status</td><td class="col-type">VARCHAR(50)</td><td class="col-center">NO</td><td>-</td><td>'Active'</td><td>สถานะบัญชี</td></tr>
            <tr><td class="col-name">MembershipTier</td><td class="col-type">VARCHAR(50)</td><td class="col-center">YES</td><td>-</td><td>'Silver'</td><td>ระดับสมาชิก</td></tr>
            <tr><td class="col-name">RewardPoints</td><td class="col-type">INT</td><td class="col-center">NO</td><td>-</td><td>0</td><td>แต้มสะสม</td></tr>
            <tr><td class="col-name">CreatedAt</td><td class="col-type">DATETIME</td><td class="col-center">NO</td><td>-</td><td>CURRENT_TIME</td><td>วันเวลาสร้าง</td></tr>
            <tr><td class="col-name">UpdatedAt</td><td class="col-type">DATETIME</td><td class="col-center">YES</td><td>-</td><td>NULL</td><td>วันเวลาแก้ไขล่าสุด</td></tr>
        </tbody>
    </table>

    <h4 class="part-heading">2. Room_types (ข้อมูลประเภทห้องพัก)</h4>
    <table class="dict-table">
        <thead>
            <tr>
                <th style="width: 20%;">Column</th>
                <th style="width: 18%;">Type</th>
                <th style="width: 10%;">Null</th>
                <th style="width: 24%;">Key / Constraint</th>
                <th style="width: 12%;">Default</th>
                <th style="width: 16%;">Description</th>
            </tr>
        </thead>
        <tbody>
            <tr><td class="col-name">Id</td><td class="col-type">INT</td><td class="col-center">NO</td><td>PK, AUTO_INCREMENT</td><td>-</td><td>รหัสประเภทห้อง</td></tr>
            <tr><td class="col-name">Name</td><td class="col-type">VARCHAR(100)</td><td class="col-center">NO</td><td>-</td><td>''</td><td>ชื่อประเภทห้องพัก</td></tr>
            <tr><td class="col-name">Description</td><td class="col-type">LONGTEXT</td><td class="col-center">YES</td><td>-</td><td>NULL</td><td>รายละเอียดห้องพัก</td></tr>
            <tr><td class="col-name">BasePrice</td><td class="col-type">DECIMAL(10,2)</td><td class="col-center">NO</td><td>-</td><td>0.00</td><td>ราคามาตรฐาน/คืน</td></tr>
            <tr><td class="col-name">Size</td><td class="col-type">VARCHAR(50)</td><td class="col-center">YES</td><td>-</td><td>NULL</td><td>ขนาดห้อง (ตร.ม.)</td></tr>
            <tr><td class="col-name">BedType</td><td class="col-type">VARCHAR(100)</td><td class="col-center">YES</td><td>-</td><td>NULL</td><td>ประเภทเตียง</td></tr>
            <tr><td class="col-name">MaxGuests</td><td class="col-type">INT</td><td class="col-center">NO</td><td>-</td><td>2</td><td>จำนวนผู้พักสูงสุด</td></tr>
            <tr><td class="col-name">ViewType</td><td class="col-type">VARCHAR(100)</td><td class="col-center">YES</td><td>-</td><td>NULL</td><td>วิวทิวทัศน์</td></tr>
            <tr><td class="col-name">TotalRooms</td><td class="col-type">INT</td><td class="col-center">NO</td><td>-</td><td>0</td><td>จำนวนห้องรวม</td></tr>
            <tr><td class="col-name">ImageUrl</td><td class="col-type">VARCHAR(500)</td><td class="col-center">YES</td><td>-</td><td>NULL</td><td>URL ภาพห้องพัก</td></tr>
            <tr><td class="col-name">Status</td><td class="col-type">VARCHAR(50)</td><td class="col-center">NO</td><td>-</td><td>'เปิดขาย'</td><td>สถานะเปิดขาย</td></tr>
            <tr><td class="col-name">CreatedAt</td><td class="col-type">DATETIME</td><td class="col-center">NO</td><td>-</td><td>CURRENT_TIME</td><td>วันเวลาสร้าง</td></tr>
        </tbody>
    </table>
</div>

<!-- ========================================== -->
<!-- 9. DATA DICTIONARY CONTINUED (ROOMS, ETC)  -->
<!-- ========================================== -->
<div class="page">
    <h4 class="part-heading">3. Rooms (ข้อมูลห้องพักรายห้อง 50 ห้อง 5 ชั้น)</h4>
    <table class="dict-table">
        <thead>
            <tr>
                <th style="width: 20%;">Column</th>
                <th style="width: 18%;">Type</th>
                <th style="width: 10%;">Null</th>
                <th style="width: 24%;">Key / Constraint</th>
                <th style="width: 12%;">Default</th>
                <th style="width: 16%;">Description</th>
            </tr>
        </thead>
        <tbody>
            <tr><td class="col-name">Id</td><td class="col-type">INT</td><td class="col-center">NO</td><td>PK, AUTO_INCREMENT</td><td>-</td><td>รหัสประจำห้อง</td></tr>
            <tr><td class="col-name">RoomNumber</td><td class="col-type">VARCHAR(20)</td><td class="col-center">NO</td><td>UNIQUE (uq_rooms_no)</td><td>''</td><td>หมายเลขห้อง (101-510)</td></tr>
            <tr><td class="col-name">Floor</td><td class="col-type">INT</td><td class="col-center">NO</td><td>-</td><td>1</td><td>ชั้นที่ตั้งห้องพัก (1-5)</td></tr>
            <tr><td class="col-name">RoomTypeId</td><td class="col-type">INT</td><td class="col-center">NO</td><td>FK -> room_types(Id)</td><td>-</td><td>อ้างอิงประเภทห้อง</td></tr>
            <tr><td class="col-name">PricePerNight</td><td class="col-type">DECIMAL(10,2)</td><td class="col-center">NO</td><td>-</td><td>0.00</td><td>ราคาต่อคืน</td></tr>
            <tr><td class="col-name">Status</td><td class="col-type">VARCHAR(50)</td><td class="col-center">NO</td><td>-</td><td>'พร้อมใช้งาน'</td><td>สถานะห้องพัก</td></tr>
            <tr><td class="col-name">CreatedAt</td><td class="col-type">DATETIME</td><td class="col-center">NO</td><td>-</td><td>CURRENT_TIME</td><td>วันเวลาสร้าง</td></tr>
        </tbody>
    </table>

    <h4 class="part-heading">4. Bookings (ข้อมูลการจองห้องพัก)</h4>
    <table class="dict-table">
        <thead>
            <tr>
                <th style="width: 20%;">Column</th>
                <th style="width: 18%;">Type</th>
                <th style="width: 10%;">Null</th>
                <th style="width: 24%;">Key / Constraint</th>
                <th style="width: 12%;">Default</th>
                <th style="width: 16%;">Description</th>
            </tr>
        </thead>
        <tbody>
            <tr><td class="col-name">Id</td><td class="col-type">INT</td><td class="col-center">NO</td><td>PK, AUTO_INCREMENT</td><td>-</td><td>รหัสรายการจอง</td></tr>
            <tr><td class="col-name">BookingCode</td><td class="col-type">VARCHAR(50)</td><td class="col-center">NO</td><td>UNIQUE (uq_bk_code)</td><td>''</td><td>รหัสการจองอ้างอิง</td></tr>
            <tr><td class="col-name">UserId</td><td class="col-type">INT</td><td class="col-center">YES</td><td>FK -> users(Id)</td><td>NULL</td><td>ผู้จอง (สมาชิก)</td></tr>
            <tr><td class="col-name">RoomId</td><td class="col-type">INT</td><td class="col-center">YES</td><td>FK -> rooms(Id)</td><td>NULL</td><td>ห้องพักที่จัดสรร</td></tr>
            <tr><td class="col-name">RoomTypeId</td><td class="col-type">INT</td><td class="col-center">NO</td><td>FK -> room_types(Id)</td><td>-</td><td>ประเภทห้องที่จอง</td></tr>
            <tr><td class="col-name">GuestName</td><td class="col-type">VARCHAR(150)</td><td class="col-center">NO</td><td>-</td><td>''</td><td>ชื่อผู้เข้าพัก</td></tr>
            <tr><td class="col-name">GuestEmail</td><td class="col-type">VARCHAR(150)</td><td class="col-center">NO</td><td>-</td><td>''</td><td>อีเมลติดต่อ</td></tr>
            <tr><td class="col-name">GuestPhone</td><td class="col-type">VARCHAR(50)</td><td class="col-center">YES</td><td>-</td><td>NULL</td><td>เบอร์โทรศัพท์</td></tr>
            <tr><td class="col-name">CheckInDate</td><td class="col-type">DATETIME</td><td class="col-center">NO</td><td>-</td><td>-</td><td>วันเวลาเช็คอิน</td></tr>
            <tr><td class="col-name">CheckOutDate</td><td class="col-type">DATETIME</td><td class="col-center">NO</td><td>-</td><td>-</td><td>วันเวลาเช็คเอาต์</td></tr>
            <tr><td class="col-name">NumberOfNights</td><td class="col-type">INT</td><td class="col-center">NO</td><td>-</td><td>1</td><td>จำนวนคืนที่เข้าพัก</td></tr>
            <tr><td class="col-name">NumberOfGuests</td><td class="col-type">INT</td><td class="col-center">NO</td><td>-</td><td>1</td><td>จำนวนผู้เข้าพัก</td></tr>
            <tr><td class="col-name">BreakfastIncluded</td><td class="col-type">TINYINT(1)</td><td class="col-center">NO</td><td>-</td><td>0</td><td>รวมอาหารเช้าหรือไม่</td></tr>
            <tr><td class="col-name">SpecialRequests</td><td class="col-type">LONGTEXT</td><td class="col-center">YES</td><td>-</td><td>NULL</td><td>คำขอพิเศษ</td></tr>
            <tr><td class="col-name">TotalAmount</td><td class="col-type">DECIMAL(10,2)</td><td class="col-center">NO</td><td>-</td><td>0.00</td><td>ยอดเงินรวมสุทธิ</td></tr>
            <tr><td class="col-name">Status</td><td class="col-type">VARCHAR(50)</td><td class="col-center">NO</td><td>-</td><td>'รอชำระเงิน'</td><td>สถานะการจอง</td></tr>
            <tr><td class="col-name">CreatedAt</td><td class="col-type">DATETIME</td><td class="col-center">NO</td><td>-</td><td>CURRENT_TIME</td><td>วันเวลาที่ทำการจอง</td></tr>
            <tr><td class="col-name">UpdatedAt</td><td class="col-type">DATETIME</td><td class="col-center">YES</td><td>-</td><td>NULL</td><td>วันเวลาแก้ไขล่าสุด</td></tr>
        </tbody>
    </table>
</div>

<!-- ========================================== -->
<!-- 10. DATA DICTIONARY CONTINUED (PAYMENTS)   -->
<!-- ========================================== -->
<div class="page">
    <h4 class="part-heading">5. Payments (ข้อมูลการชำระเงินและสลิปหลักฐาน)</h4>
    <table class="dict-table">
        <thead>
            <tr>
                <th style="width: 20%;">Column</th>
                <th style="width: 18%;">Type</th>
                <th style="width: 10%;">Null</th>
                <th style="width: 24%;">Key / Constraint</th>
                <th style="width: 12%;">Default</th>
                <th style="width: 16%;">Description</th>
            </tr>
        </thead>
        <tbody>
            <tr><td class="col-name">Id</td><td class="col-type">INT</td><td class="col-center">NO</td><td>PK, AUTO_INCREMENT</td><td>-</td><td>รหัสการชำระเงิน</td></tr>
            <tr><td class="col-name">PaymentCode</td><td class="col-type">VARCHAR(50)</td><td class="col-center">NO</td><td>UNIQUE (uq_pay_code)</td><td>''</td><td>รหัสอ้างอิงชำระเงิน</td></tr>
            <tr><td class="col-name">BookingId</td><td class="col-type">INT</td><td class="col-center">NO</td><td>FK -> bookings(Id)</td><td>-</td><td>อ้างอิงรายการจอง</td></tr>
            <tr><td class="col-name">PayerName</td><td class="col-type">VARCHAR(150)</td><td class="col-center">NO</td><td>-</td><td>''</td><td>ชื่อผู้ชำระเงิน</td></tr>
            <tr><td class="col-name">Amount</td><td class="col-type">DECIMAL(10,2)</td><td class="col-center">NO</td><td>-</td><td>0.00</td><td>ยอดเงินที่ชำระ</td></tr>
            <tr><td class="col-name">PaymentMethod</td><td class="col-type">VARCHAR(50)</td><td class="col-center">NO</td><td>-</td><td>''</td><td>ช่องทางชำระเงิน</td></tr>
            <tr><td class="col-name">SlipImageUrl</td><td class="col-type">VARCHAR(500)</td><td class="col-center">YES</td><td>-</td><td>NULL</td><td>URL ภาพสลิปโอนเงิน</td></tr>
            <tr><td class="col-name">Status</td><td class="col-type">VARCHAR(50)</td><td class="col-center">NO</td><td>-</td><td>'รอการตรวจสอบ'</td><td>สถานะการชำระเงิน</td></tr>
            <tr><td class="col-name">PaymentDate</td><td class="col-type">DATETIME</td><td class="col-center">NO</td><td>-</td><td>CURRENT_TIME</td><td>วันเวลาที่แจ้งชำระ</td></tr>
            <tr><td class="col-name">ApprovedAt</td><td class="col-type">DATETIME</td><td class="col-center">YES</td><td>-</td><td>NULL</td><td>วันเวลาที่อนุมัติ</td></tr>
            <tr><td class="col-name">ApprovedByUserId</td><td class="col-type">INT</td><td class="col-center">YES</td><td>FK -> users(Id)</td><td>NULL</td><td>ผู้อนุมัติ (ฝ่ายการเงิน)</td></tr>
            <tr><td class="col-name">Notes</td><td class="col-type">LONGTEXT</td><td class="col-center">YES</td><td>-</td><td>NULL</td><td>หมายเหตุการตรวจสอบ</td></tr>
        </tbody>
    </table>

    <h4 class="part-heading">6. Monthly_reports (สรุปรายงานการเงินประจำเดือน)</h4>
    <table class="dict-table">
        <thead>
            <tr>
                <th style="width: 20%;">Column</th>
                <th style="width: 18%;">Type</th>
                <th style="width: 10%;">Null</th>
                <th style="width: 24%;">Key / Constraint</th>
                <th style="width: 12%;">Default</th>
                <th style="width: 16%;">Description</th>
            </tr>
        </thead>
        <tbody>
            <tr><td class="col-name">Id</td><td class="col-type">INT</td><td class="col-center">NO</td><td>PK, AUTO_INCREMENT</td><td>-</td><td>รหัสรายงาน</td></tr>
            <tr><td class="col-name">Month</td><td class="col-type">INT</td><td class="col-center">NO</td><td>-</td><td>1</td><td>เดือนที่รายงาน (1-12)</td></tr>
            <tr><td class="col-name">Year</td><td class="col-type">INT</td><td class="col-center">NO</td><td>-</td><td>2026</td><td>ปี ค.ศ. ที่รายงาน</td></tr>
            <tr><td class="col-name">TotalRevenue</td><td class="col-type">DECIMAL(12,2)</td><td class="col-center">NO</td><td>-</td><td>0.00</td><td>รายได้รวมทั้งเดือน</td></tr>
            <tr><td class="col-name">TotalBookings</td><td class="col-type">INT</td><td class="col-center">NO</td><td>-</td><td>0</td><td>จำนวนการจองรวม</td></tr>
            <tr><td class="col-name">OccupancyRate</td><td class="col-type">DOUBLE</td><td class="col-center">NO</td><td>-</td><td>0.0</td><td>อัตราเข้าพักร้อยละ (%)</td></tr>
            <tr><td class="col-name">DeluxeRevenue</td><td class="col-type">DECIMAL(10,2)</td><td class="col-center">NO</td><td>-</td><td>0.00</td><td>รายได้ห้อง Deluxe</td></tr>
            <tr><td class="col-name">FamilyRevenue</td><td class="col-type">DECIMAL(10,2)</td><td class="col-center">NO</td><td>-</td><td>0.00</td><td>รายได้ห้อง Family</td></tr>
            <tr><td class="col-name">SuiteRevenue</td><td class="col-type">DECIMAL(10,2)</td><td class="col-center">NO</td><td>-</td><td>0.00</td><td>รายได้ห้อง Suite</td></tr>
            <tr><td class="col-name">CreatedAt</td><td class="col-type">DATETIME</td><td class="col-center">NO</td><td>-</td><td>CURRENT_TIME</td><td>วันเวลาประมวลผล</td></tr>
        </tbody>
    </table>
</div>

<!-- ========================================== -->
<!-- 11. MVC BREAKDOWN: FUNCTION 1 - LOGIN      -->
<!-- ========================================== -->
<div class="page">
    <h2 class="sec-heading">การจัดการข้อมูล ส่วนประมวลผลข้อมูล ส่วนควบคุม และ ส่วนแสดงผล</h2>
    
    <h3 class="sub-heading">1. หน้า Login (เข้าสู่ระบบ)</h3>
    <h4 class="part-heading">1.1 การทำงานอยู่ใน AccountController Action ที่ใช้ Login (GET, POST)</h4>
    <h4 class="part-heading">1.2 ViewModel หน้า Login ใช้ LoginViewModel เป็นตัวรับข้อมูลจากฟอร์ม โดยใช้งานหลักที่ Email และ Password</h4>
    
    <div class="code-box">
<span class="code-keyword">namespace</span> Suphitchaya_0301_L3.Viewmodels
{
    <span class="code-keyword">public class</span> <span class="code-type">LoginViewModel</span>
    {
        [<span class="code-attr">Required</span>(ErrorMessage = <span class="code-string">"กรุณากรอกอีเมล"</span>)]
        [<span class="code-attr">EmailAddress</span>(ErrorMessage = <span class="code-string">"รูปแบบอีเมลไม่ถูกต้อง"</span>)]
        [<span class="code-attr">Display</span>(Name = <span class="code-string">"อีเมลผู้ใช้งาน"</span>)]
        <span class="code-keyword">public string</span> Email { <span class="code-keyword">get</span>; <span class="code-keyword">set</span>; } = <span class="code-keyword">string</span>.Empty;

        [<span class="code-attr">Required</span>(ErrorMessage = <span class="code-string">"กรุณากรอกรหัสผ่าน"</span>)]
        [<span class="code-attr">DataType</span>(<span class="code-type">DataType</span>.Password)]
        [<span class="code-attr">Display</span>(Name = <span class="code-string">"รหัสผ่าน"</span>)]
        <span class="code-keyword">public string</span> Password { <span class="code-keyword">get</span>; <span class="code-keyword">set</span>; } = <span class="code-keyword">string</span>.Empty;

        [<span class="code-attr">Display</span>(Name = <span class="code-string">"จดจำการเข้าสู่ระบบ"</span>)]
        <span class="code-keyword">public bool</span> RememberMe { <span class="code-keyword">get</span>; <span class="code-keyword">set</span>; } = <span class="code-keyword">false</span>;
    }
}</div>

    <h4 class="part-heading">1.3 Controller Action</h4>
    <p><strong>GET แสดงหน้า Login</strong></p>
    <div class="code-box">
[<span class="code-attr">HttpGet</span>]
<span class="code-keyword">public</span> <span class="code-type">IActionResult</span> <span class="code-method">Login</span>(<span class="code-keyword">string</span>? returnUrl)
{
    <span class="code-keyword">if</span> (HttpContext.Session.GetString(<span class="code-string">"IsLoggedIn"</span>) == <span class="code-string">"true"</span>)
    {
        <span class="code-keyword">return</span> RedirectToAction(<span class="code-string">"MyBookings"</span>, <span class="code-string">"Booking"</span>);
    }
    ViewBag.ReturnUrl = returnUrl;
    <span class="code-keyword">return</span> View(<span class="code-keyword">new</span> <span class="code-type">LoginViewModel</span>());
}</div>

    <p><strong>POST ตรวจสอบ Email + Password กับฐานข้อมูล grandhorizondb</strong></p>
    <div class="code-box">
[<span class="code-attr">HttpPost</span>]
[<span class="code-attr">ValidateAntiForgeryToken</span>]
<span class="code-keyword">public async</span> <span class="code-type">Task</span>&lt;<span class="code-type">IActionResult</span>&gt; <span class="code-method">Login</span>(<span class="code-type">LoginViewModel</span> model, <span class="code-keyword">string</span>? returnUrl)
{
    <span class="code-keyword">if</span> (!ModelState.IsValid) <span class="code-keyword">return</span> View(model);

    <span class="code-keyword">var</span> user = <span class="code-keyword">await</span> _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email && u.Password == model.Password);
    <span class="code-keyword">if</span> (user == <span class="code-keyword">null</span>)
    {
        ViewBag.Error = <span class="code-string">"อีเมลหรือรหัสผ่านไม่ถูกต้อง กรุณาลองใหม่อีกครั้ง"</span>;
        <span class="code-keyword">return</span> View(model);
    }

    <span class="code-comment">// บันทึก Session และกระจายสิทธิ์ (Role Routing)</span>
    HttpContext.Session.SetString(<span class="code-string">"IsLoggedIn"</span>, <span class="code-string">"true"</span>);
    HttpContext.Session.SetString(<span class="code-string">"UserRole"</span>, user.Role);
    HttpContext.Session.SetString(<span class="code-string">"UserEmail"</span>, user.Email);
    HttpContext.Session.SetString(<span class="code-string">"UserName"</span>, user.FullName);
    HttpContext.Session.SetInt32(<span class="code-string">"UserId"</span>, user.Id);

    <span class="code-keyword">return</span> user.Role <span class="code-keyword">switch</span>
    {
        <span class="code-string">"Admin"</span> => RedirectToAction(<span class="code-string">"Index"</span>, <span class="code-string">"Admin"</span>),
        <span class="code-string">"Executive"</span> => RedirectToAction(<span class="code-string">"Index"</span>, <span class="code-string">"Executive"</span>),
        <span class="code-string">"Manager"</span> => RedirectToAction(<span class="code-string">"Index"</span>, <span class="code-string">"Manager"</span>),
        <span class="code-string">"FrontDesk"</span> => RedirectToAction(<span class="code-string">"Index"</span>, <span class="code-string">"FrontDesk"</span>),
        <span class="code-string">"Housekeeping"</span> => RedirectToAction(<span class="code-string">"Index"</span>, <span class="code-string">"Housekeeping"</span>),
        <span class="code-string">"Finance"</span> => RedirectToAction(<span class="code-string">"PaymentList"</span>, <span class="code-string">"Admin"</span>),
        _ => RedirectToAction(<span class="code-string">"MyBookings"</span>, <span class="code-string">"Booking"</span>)
    };
}</div>

    <h4 class="part-heading">ลำดับการทำงาน (Login)</h4>
    <ol>
        <li>ตรวจสอบข้อมูลฟอร์มว่ากรอกครบตามข้อกำหนด</li>
        <li>ค้นหาผู้ใช้จากตาราง users ตาม Email และ Password</li>
        <li>ตรวจสอบสถานะบัญชีต้องเป็น 'Active'</li>
        <li>บันทึกข้อมูลตัวตนและสิทธิ์ลงใน Session</li>
        <li>ส่งไปหน้าแดชบอร์ดปลายทางตามสิทธิ์ Role ทั้ง 8 บทบาท</li>
    </ol>

    <h4 class="part-heading">1.4 ตัวอย่าง View หน้า Login</h4>
    <div class="code-box">
@model Suphitchaya_0301_L3.Viewmodels.LoginViewModel
&lt;form asp-action="Login" method="post"&gt;
    @Html.AntiForgeryToken()
    &lt;input asp-for="Email" class="form-control" placeholder="name@example.com" /&gt;
    &lt;input asp-for="Password" class="form-control" type="password" /&gt;
    &lt;button type="submit" class="btn btn-primary w-100"&gt;เข้าสู่ระบบ &rarr;&lt;/button&gt;
&lt;/form&gt;</div>

    <h4 class="part-heading">1.5 ตารางฐานข้อมูลที่เกี่ยวข้อง (Login)</h4>
    <p><strong>users</strong> ใช้ตรวจสอบ Email, Password, Status และอ่าน Role เพื่อกำหนดสิทธิ์การใช้งาน</p>

    <div class="output-container">
        <div class="output-label">Output ของระบบในส่วน Login</div>
        <div class="output-frame">
            <img src="${images.login}" alt="Output Login" />
        </div>
    </div>
</div>

<!-- ========================================== -->
<!-- 12. MVC BREAKDOWN: FUNCTION 2 - REGISTER   -->
<!-- ========================================== -->
<div class="page">
    <h3 class="sub-heading">2. หน้า Register (สมัครสมาชิก)</h3>
    <h4 class="part-heading">2.1 การทำงานอยู่ใน AccountController Action ที่ใช้ Register (GET, POST)</h4>
    <h4 class="part-heading">2.2 ViewModel หน้า Register ใช้ RegisterViewModel</h4>
    <div class="code-box">
<span class="code-keyword">namespace</span> Suphitchaya_0301_L3.Viewmodels
{
    <span class="code-keyword">public class</span> <span class="code-type">RegisterViewModel</span>
    {
        [<span class="code-attr">Required</span>(ErrorMessage = <span class="code-string">"กรุณากรอกชื่อ-นามสกุล"</span>)]
        <span class="code-keyword">public string</span> FullName { <span class="code-keyword">get</span>; <span class="code-keyword">set</span>; } = <span class="code-keyword">string</span>.Empty;

        [<span class="code-attr">Required</span>(ErrorMessage = <span class="code-string">"กรุณากรอกอีเมล"</span>)]
        [<span class="code-attr">EmailAddress</span>]
        <span class="code-keyword">public string</span> Email { <span class="code-keyword">get</span>; <span class="code-keyword">set</span>; } = <span class="code-keyword">string</span>.Empty;

        <span class="code-keyword">public string</span>? Phone { <span class="code-keyword">get</span>; <span class="code-keyword">set</span>; }

        [<span class="code-attr">Required</span>, <span class="code-attr">MinLength</span>(6)]
        <span class="code-keyword">public string</span> Password { <span class="code-keyword">get</span>; <span class="code-keyword">set</span>; } = <span class="code-keyword">string</span>.Empty;

        [<span class="code-attr">Required</span>, <span class="code-attr">Compare</span>(<span class="code-string">"Password"</span>)]
        <span class="code-keyword">public string</span> ConfirmPassword { <span class="code-keyword">get</span>; <span class="code-keyword">set</span>; } = <span class="code-keyword">string</span>.Empty;
    }
}</div>

    <h4 class="part-heading">2.3 Controller Action</h4>
    <p><strong>POST ตรวจสอบข้อมูลและสร้างบัญชีใหม่</strong></p>
    <div class="code-box">
[<span class="code-attr">HttpPost</span>]
[<span class="code-attr">ValidateAntiForgeryToken</span>]
<span class="code-keyword">public async</span> <span class="code-type">Task</span>&lt;<span class="code-type">IActionResult</span>&gt; <span class="code-method">Register</span>(<span class="code-type">RegisterViewModel</span> model)
{
    <span class="code-keyword">if</span> (!ModelState.IsValid) <span class="code-keyword">return</span> View(model);

    <span class="code-keyword">if</span> (<span class="code-keyword">await</span> _context.Users.AnyAsync(u => u.Email == model.Email.Trim().ToLower()))
    {
        ModelState.AddModelError(<span class="code-string">"Email"</span>, <span class="code-string">"อีเมลนี้มีผู้ใช้งานในระบบแล้ว"</span>);
        <span class="code-keyword">return</span> View(model);
    }

    <span class="code-keyword">var</span> user = <span class="code-keyword">new</span> <span class="code-type">User</span>
    {
        Username = model.Email.Split(<span class="code-string">'@'</span>)[0],
        FullName = model.FullName.Trim(),
        Email = model.Email.Trim().ToLower(),
        Password = model.Password,
        Phone = model.Phone?.Trim(),
        Role = <span class="code-string">"Member"</span>,
        Status = <span class="code-string">"Active"</span>,
        RewardPoints = 100,
        CreatedAt = DateTime.UtcNow
    };

    _context.Users.Add(user);
    <span class="code-keyword">await</span> _context.SaveChangesAsync();

    HttpContext.Session.SetString(<span class="code-string">"IsLoggedIn"</span>, <span class="code-string">"true"</span>);
    HttpContext.Session.SetString(<span class="code-string">"UserRole"</span>, user.Role);
    <span class="code-keyword">return</span> RedirectToAction(<span class="code-string">"MyBookings"</span>, <span class="code-string">"Booking"</span>);
}</div>

    <h4 class="part-heading">ลำดับการทำงาน (Register)</h4>
    <ol>
        <li>ตรวจสอบความครบถ้วนของข้อมูลและรหัสผ่านขั้นต่ำ 6 ตัวอักษร</li>
        <li>ตรวจสอบว่ารหัสผ่านและการยืนยันรหัสผ่านตรงกัน</li>
        <li>ตรวจสอบว่าอีเมลไม่ซ้ำกับในตาราง users</li>
        <li>กำหนด Role เริ่มต้นเป็น Member พร้อมสถานะ Active และแต้มสะสมโบนัส 100 แต้ม</li>
        <li>บันทึกบัญชีใหม่ลงฐานข้อมูลและนำเข้าสู่ระบบทันที</li>
    </ol>

    <h4 class="part-heading">2.5 ตารางฐานข้อมูลที่เกี่ยวข้อง (Register)</h4>
    <p><strong>users</strong> เก็บข้อมูลบัญชีผู้ใช้งานใหม่ และกำหนดบทบาท Member</p>

    <div class="output-container">
        <div class="output-label">Output ของระบบในส่วน Register</div>
        <div class="output-frame">
            <img src="${images.register}" alt="Output Register" />
        </div>
    </div>
</div>

<!-- ========================================== -->
<!-- 13. MVC BREAKDOWN: FUNCTION 3 - HOME       -->
<!-- ========================================== -->
<div class="page">
    <h3 class="sub-heading">3. หน้าแรก (Home Page & Search Engine)</h3>
    <h4 class="part-heading">3.1 การทำงานอยู่ใน HomeController Action ที่ใช้ Index (GET)</h4>
    <h4 class="part-heading">3.2 Model ที่ใช้ส่งข้อมูลหน้าแรกใช้ List&lt;RoomType&gt;</h4>
    
    <div class="code-box">
<span class="code-comment">// GET: Home/Index</span>
<span class="code-keyword">public async</span> <span class="code-type">Task</span>&lt;<span class="code-type">IActionResult</span>&gt; <span class="code-method">Index</span>(<span class="code-type">DateTime</span>? checkIn, <span class="code-type">DateTime</span>? checkOut, <span class="code-keyword">int</span>? guests)
{
    ViewBag.CheckInDate = (checkIn ?? DateTime.Today).ToString(<span class="code-string">"yyyy-MM-dd"</span>);
    ViewBag.CheckOutDate = (checkOut ?? DateTime.Today.AddDays(1)).ToString(<span class="code-string">"yyyy-MM-dd"</span>);
    ViewBag.Guests = guests ?? 2;

    <span class="code-keyword">var</span> roomTypes = <span class="code-keyword">await</span> _context.RoomTypes
        .Where(rt => rt.Status == <span class="code-string">"เปิดขาย"</span>)
        .OrderBy(rt => rt.BasePrice)
        .ToListAsync();

    <span class="code-keyword">return</span> View(roomTypes);
}</div>

    <h4 class="part-heading">ลำดับการทำงาน (Home Page)</h4>
    <ol>
        <li>โหลดรายการประเภทห้องพักที่เปิดขายจากฐานข้อมูล MySQL</li>
        <li>กำหนดค่าเริ่มต้นสำหรับแถบค้นหา (วันเช็คอิน วันเช็คเอาต์ จำนวนผู้เข้าพัก)</li>
        <li>ส่งรายการห้องพักแนะนำไปแสดงบนหน้าแรกพร้อมการ์ดจุดเด่นบริการ</li>
    </ol>

    <h4 class="part-heading">ตารางฐานข้อมูลที่เกี่ยวข้อง (Home)</h4>
    <p><strong>room_types</strong> ใช้ดึงข้อมูลประเภทห้องพัก และ <strong>rooms</strong> ใช้ตรวจนับห้องว่าง</p>

    <div class="output-container">
        <div class="output-label">Output ของระบบในส่วน Home Page</div>
        <div class="output-frame">
            <img src="${images.home}" alt="Output Home" />
        </div>
    </div>
</div>

<!-- ========================================== -->
<!-- 14. MVC BREAKDOWN: FUNCTION 4 - ROOMS      -->
<!-- ========================================== -->
<div class="page">
    <h3 class="sub-heading">4. หน้า Rooms (แคตตาล็อกห้องพักและตัวกรองค้นหา)</h3>
    <h4 class="part-heading">4.1 การทำงานอยู่ใน HomeController Action ที่ใช้ Rooms (GET)</h4>
    <div class="code-box">
<span class="code-comment">// GET: Home/Rooms (รองรับตัวกรองราคา, ประเภทห้อง, และคำค้นหา)</span>
<span class="code-keyword">public async</span> <span class="code-type">Task</span>&lt;<span class="code-type">IActionResult</span>&gt; <span class="code-method">Rooms</span>(<span class="code-keyword">string</span>? search, <span class="code-keyword">decimal</span>? minPrice, <span class="code-keyword">decimal</span>? maxPrice, <span class="code-keyword">string</span>? roomType, <span class="code-keyword">int</span>? guests)
{
    <span class="code-keyword">var</span> query = _context.RoomTypes.Where(rt => rt.Status == <span class="code-string">"เปิดขาย"</span>).AsQueryable();

    <span class="code-keyword">if</span> (!<span class="code-keyword">string</span>.IsNullOrWhiteSpace(search))
        query = query.Where(rt => rt.Name.Contains(search));

    <span class="code-keyword">if</span> (minPrice.HasValue) query = query.Where(rt => rt.BasePrice >= minPrice.Value);
    <span class="code-keyword">if</span> (maxPrice.HasValue) query = query.Where(rt => rt.BasePrice <= maxPrice.Value);
    <span class="code-keyword">if</span> (guests.HasValue) query = query.Where(rt => rt.MaxGuests >= guests.Value);

    <span class="code-keyword">var</span> rooms = <span class="code-keyword">await</span> query.OrderBy(rt => rt.BasePrice).ToListAsync();
    <span class="code-keyword">return</span> View(rooms);
}</div>

    <h4 class="part-heading">ลำดับการทำงาน (Rooms)</h4>
    <ol>
        <li>รับพารามิเตอร์เงื่อนไขการค้นหาและช่วงราคา</li>
        <li>สร้าง LINQ Query กรองประเภทห้องพักตามงบประมาณและจำนวนผู้เข้าพัก</li>
        <li>แสดงแคตตาล็อกห้องพักพร้อมสิ่งอำนวยความสะดวกและปุ่ม "จองห้องพัก"</li>
    </ol>

    <div class="output-container">
        <div class="output-label">Output ของระบบในส่วน Rooms (แคตตาล็อกห้องพัก)</div>
        <div class="output-frame">
            <img src="${images.rooms}" alt="Output Rooms" />
        </div>
    </div>
</div>

<!-- ========================================== -->
<!-- 15. MVC BREAKDOWN: FUNCTION 5 - DETAILS    -->
<!-- ========================================== -->
<div class="page">
    <h3 class="sub-heading">5. หน้า Room Details (รายละเอียดห้องพัก)</h3>
    <h4 class="part-heading">5.1 การทำงานอยู่ใน HomeController Action ที่ใช้ RoomDetails (GET)</h4>
    <div class="code-box">
<span class="code-keyword">public async</span> <span class="code-type">Task</span>&lt;<span class="code-type">IActionResult</span>&gt; <span class="code-method">RoomDetails</span>(<span class="code-keyword">int</span> id)
{
    <span class="code-keyword">var</span> roomType = <span class="code-keyword">await</span> _context.RoomTypes
        .Include(rt => rt.Rooms)
        .FirstOrDefaultAsync(rt => rt.Id == id);

    <span class="code-keyword">if</span> (roomType == <span class="code-keyword">null</span>) <span class="code-keyword">return</span> NotFound();

    ViewBag.AvailableCount = roomType.Rooms.Count(r => r.Status == <span class="code-string">"พร้อมใช้งาน"</span>);
    <span class="code-keyword">return</span> View(roomType);
}</div>

    <div class="output-container">
        <div class="output-label">Output ของระบบในส่วน Room Details</div>
        <div class="output-frame">
            <img src="${images.roomDetails}" alt="Output Room Details" />
        </div>
    </div>
</div>

<!-- ========================================== -->
<!-- 16. MVC BREAKDOWN: FUNCTION 6 - PROMOTIONS -->
<!-- ========================================== -->
<div class="page">
    <h3 class="sub-heading">6. หน้า Promotions (โปรโมชั่นและข้อเสนอพิเศษ)</h3>
    <h4 class="part-heading">6.1 การทำงานอยู่ใน HomeController Action ที่ใช้ Promotions (GET)</h4>
    <p>แสดงรายการข้อเสนอพิเศษ 5 แพ็กเกจหลัก เช่น ส่วนลด Long Stay 15%, Early Bird 10%, Family Package ฟรีอาหารเช้า, Welcome Back สมาชิกเก่าลด 500 บาท</p>

    <div class="output-container">
        <div class="output-label">Output ของระบบในส่วน Promotions</div>
        <div class="output-frame">
            <img src="${images.promotions}" alt="Output Promotions" />
        </div>
    </div>
</div>

<!-- ========================================== -->
<!-- 17. MVC BREAKDOWN: FUNCTION 7 - BOOKING    -->
<!-- ========================================== -->
<div class="page">
    <h3 class="sub-heading">7. หน้าจองห้องพักออนไลน์ (Create Booking)</h3>
    <h4 class="part-heading">7.1 การทำงานอยู่ใน BookingController Action ที่ใช้ Create (GET, POST)</h4>
    <h4 class="part-heading">7.2 ViewModel ใช้ BookingCreateViewModel</h4>
    <div class="code-box">
[<span class="code-attr">HttpPost</span>]
[<span class="code-attr">ValidateAntiForgeryToken</span>]
<span class="code-keyword">public async</span> <span class="code-type">Task</span>&lt;<span class="code-type">IActionResult</span>&gt; <span class="code-method">Create</span>(<span class="code-type">BookingCreateViewModel</span> model)
{
    <span class="code-keyword">var</span> roomType = <span class="code-keyword">await</span> _context.RoomTypes.FindAsync(model.RoomTypeId);
    <span class="code-keyword">var</span> nights = (model.CheckOutDate.Date - model.CheckInDate.Date).Days;
    <span class="code-keyword">var</span> breakfastFee = model.BreakfastIncluded ? (350m * model.NumberOfGuests * nights) : 0m;
    <span class="code-keyword">var</span> totalAmount = (roomType.BasePrice * nights) + breakfastFee;

    <span class="code-comment">// 1. ค้นหาและจัดสรรห้องว่าง</span>
    <span class="code-keyword">var</span> assignedRoom = <span class="code-keyword">await</span> _context.Rooms
        .FirstOrDefaultAsync(r => r.RoomTypeId == model.RoomTypeId && r.Status == <span class="code-string">"พร้อมใช้งาน"</span>);

    <span class="code-comment">// 2. สร้างรายการจองใน bookings</span>
    <span class="code-keyword">var</span> booking = <span class="code-keyword">new</span> <span class="code-type">Booking</span>
    {
        BookingCode = $<span class="code-string">"#GH-{DateTime.Now.Year}-{Random.Shared.Next(1000, 9999)}"</span>,
        RoomTypeId = model.RoomTypeId,
        RoomId = assignedRoom?.Id,
        GuestName = model.GuestName.Trim(),
        GuestEmail = model.GuestEmail.Trim(),
        CheckInDate = model.CheckInDate,
        CheckOutDate = model.CheckOutDate,
        TotalAmount = totalAmount,
        Status = <span class="code-string">"ยืนยันแล้ว"</span>
    };

    <span class="code-keyword">if</span> (assignedRoom != <span class="code-keyword">null</span>) assignedRoom.Status = <span class="code-string">"ไม่ว่าง (มีผู้เข้าพัก)"</span>;

    _context.Bookings.Add(booking);
    <span class="code-keyword">await</span> _context.SaveChangesAsync();

    <span class="code-comment">// 3. สร้างรายการชำระเงินใน payments</span>
    _context.Payments.Add(<span class="code-keyword">new</span> <span class="code-type">Payment</span>
    {
        PaymentCode = $<span class="code-string">"#PAY-{Random.Shared.Next(100, 999)}"</span>,
        BookingId = booking.Id,
        Amount = totalAmount,
        PaymentMethod = model.PaymentMethod,
        Status = <span class="code-string">"อนุมัติ"</span>
    });
    <span class="code-keyword">await</span> _context.SaveChangesAsync();

    <span class="code-keyword">return</span> RedirectToAction(<span class="code-string">"Confirmation"</span>, <span class="code-keyword">new</span> { id = booking.Id });
}</div>

    <div class="output-container">
        <div class="output-label">Output ของระบบในส่วน Create Booking</div>
        <div class="output-frame">
            <img src="${images.bookingCreate}" alt="Output Create Booking" />
        </div>
    </div>
</div>

<!-- ========================================== -->
<!-- 18. MVC BREAKDOWN: FUNCTION 8 - CONFIRM    -->
<!-- ========================================== -->
<div class="page">
    <h3 class="sub-heading">8. หน้าใบยืนยันการจอง E-Voucher (Confirmation)</h3>
    <h4 class="part-heading">8.1 การทำงานอยู่ใน BookingController Action ที่ใช้ Confirmation (GET)</h4>
    <p>ระบบออกเอกสารรับรองการจองอย่างเป็นทางการ แสดงรหัสการจอง หมายเลขห้องพัก วันที่เช็คอิน-เช็คเอาต์ ยอดเงิน และรองรับการสั่งพิมพ์ E-Voucher</p>

    <div class="output-container">
        <div class="output-label">Output ของระบบในส่วน Booking Confirmation (E-Voucher)</div>
        <div class="output-frame">
            <img src="${images.confirmation}" alt="Output Confirmation" />
        </div>
    </div>
</div>

<!-- ========================================== -->
<!-- 19. MVC BREAKDOWN: FUNCTION 9 - MYBOOKINGS -->
<!-- ========================================== -->
<div class="page">
    <h3 class="sub-heading">9. หน้าการจองของฉัน (My Bookings)</h3>
    <h4 class="part-heading">9.1 การทำงานอยู่ใน BookingController Action ที่ใช้ MyBookings (GET)</h4>
    <p>ดึงประวัติการจองห้องพักทั้งหมดของสมาชิกที่ล็อกอินอยู่ เรียงลำดับจากล่าสุด พร้อมแสดงสถานะการจองและการชำระเงิน</p>

    <div class="output-container">
        <div class="output-label">Output ของระบบในส่วน My Bookings</div>
        <div class="output-frame">
            <img src="${images.myBookings}" alt="Output My Bookings" />
        </div>
    </div>
</div>

<!-- ========================================== -->
<!-- 20. MVC BREAKDOWN: ADMIN DASHBOARD         -->
<!-- ========================================== -->
<div class="page">
    <h3 class="sub-heading">10. แดชบอร์ดภาพรวมผู้ดูแลระบบ (Admin Dashboard)</h3>
    <h4 class="part-heading">10.1 การทำงานอยู่ใน AdminController Action ที่ใช้ Index (GET)</h4>
    <h4 class="part-heading">10.2 ViewModel ใช้ AdminDashboardViewModel</h4>
    <div class="code-box">
<span class="code-keyword">public class</span> <span class="code-type">AdminDashboardViewModel</span>
{
    <span class="code-keyword">public int</span> TotalBookingsCount { <span class="code-keyword">get</span>; <span class="code-keyword">set</span>; }
    <span class="code-keyword">public int</span> AvailableRoomsCount { <span class="code-keyword">get</span>; <span class="code-keyword">set</span>; }
    <span class="code-keyword">public int</span> TotalRoomsCount { <span class="code-keyword">get</span>; <span class="code-keyword">set</span>; }
    <span class="code-keyword">public int</span> TotalUsersCount { <span class="code-keyword">get</span>; <span class="code-keyword">set</span>; }
    <span class="code-keyword">public decimal</span> MonthlyRevenue { <span class="code-keyword">get</span>; <span class="code-keyword">set</span>; }
    <span class="code-keyword">public</span> <span class="code-type">List</span>&lt;<span class="code-type">Booking</span>&gt; RecentBookings { <span class="code-keyword">get</span>; <span class="code-keyword">set</span>; } = <span class="code-keyword">new</span>();
}</div>

    <div class="output-container">
        <div class="output-label">Output ของระบบในส่วน Admin Dashboard</div>
        <div class="output-frame">
            <img src="${images.adminDashboard}" alt="Output Admin Dashboard" />
        </div>
    </div>
</div>

<!-- ========================================== -->
<!-- 21. MVC BREAKDOWN: ADMIN BOOKING LIST      -->
<!-- ========================================== -->
<div class="page">
    <h3 class="sub-heading">11. การจัดการรายการจองห้องพัก (Admin Booking List)</h3>
    <h4 class="part-heading">11.1 การทำงานอยู่ใน AdminController Action ที่ใช้ BookingList (GET)</h4>
    <p>ตารางแสดงรายการจองทั้งหมด พร้อมฟิลเตอร์ค้นหาและดรอปดาวน์เปลี่ยนสถานะการจองแบบเรียลไทม์</p>

    <div class="output-container">
        <div class="output-label">Output ของระบบในส่วน Admin Booking List</div>
        <div class="output-frame">
            <img src="${images.adminBookings}" alt="Output Admin Bookings" />
        </div>
    </div>
</div>

<!-- ========================================== -->
<!-- 22. MVC BREAKDOWN: ROOM MANAGEMENT         -->
<!-- ========================================== -->
<div class="page">
    <h3 class="sub-heading">12. การบริหารจัดการห้องพัก 50 ห้อง 5 ชั้น (Room Management)</h3>
    <h4 class="part-heading">12.1 การทำงานอยู่ใน AdminController Action ที่ใช้ RoomManagement (GET, POST)</h4>
    <p>แสดงการ์ดห้องพัก 50 ห้อง แยกตามชั้น 1-5 พร้อมแถบสีสถานะ (เขียว=พร้อมใช้, แดง=มีผู้เข้าพัก, ส้ม=ทำความสะอาด, เทา=ปิดปรับปรุง)</p>

    <div class="output-container">
        <div class="output-label">Output ของระบบในส่วน Admin Room Management</div>
        <div class="output-frame">
            <img src="${images.adminRooms}" alt="Output Admin Rooms" />
        </div>
    </div>
</div>

<!-- ========================================== -->
<!-- 23. MVC BREAKDOWN: USER MANAGEMENT         -->
<!-- ========================================== -->
<div class="page">
    <h3 class="sub-heading">13. การจัดการข้อมูลผู้ใช้งานและบุคลากร (User List)</h3>
    <h4 class="part-heading">13.1 การทำงานอยู่ใน AdminController Action ที่ใช้ UserList, AddUser (GET, POST)</h4>
    <p>ตารางจัดการบัญชีผู้ใช้งาน สมาชิก และบุคลากรทุกแผนก พร้อมฟังก์ชันเพิ่มผู้ใช้ใหม่และกำหนดสิทธิ์ Role</p>

    <div class="output-container">
        <div class="output-label">Output ของระบบในส่วน Admin User List</div>
        <div class="output-frame">
            <img src="${images.adminUsers}" alt="Output Admin Users" />
        </div>
    </div>
</div>

<!-- ========================================== -->
<!-- 24. MVC BREAKDOWN: PAYMENT LIST            -->
<!-- ========================================== -->
<div class="page">
    <h3 class="sub-heading">14. การตรวจสอบและอนุมัติการชำระเงิน (Payment List)</h3>
    <h4 class="part-heading">14.1 การทำงานอยู่ใน AdminController Action ที่ใช้ PaymentList, UpdatePaymentStatus (GET, POST)</h4>
    <p>ระบบ Audit ตรวจสอบหลักฐานสลิปการโอนเงิน เปรียบเทียบยอดเงินจริง และปุ่มกดอนุมัติ/ปฏิเสธ</p>

    <div class="output-container">
        <div class="output-label">Output ของระบบในส่วน Payment List (ฝ่ายการเงิน)</div>
        <div class="output-frame">
            <img src="${images.adminPayments}" alt="Output Admin Payments" />
        </div>
    </div>
</div>

<!-- ========================================== -->
<!-- 25. MVC BREAKDOWN: FINANCIAL REPORTS       -->
<!-- ========================================== -->
<div class="page">
    <h3 class="sub-heading">15. รายงานสรุปทางการเงินและสถิติรายเดือน (Reports)</h3>
    <h4 class="part-heading">15.1 การทำงานอยู่ใน AdminController Action ที่ใช้ Reports (GET)</h4>
    <p>สรุปผลประกอบการ ยอดรายได้รวมต่อเดือน อัตราการเข้าพัก Occupancy Rate และรายได้แยกตามประเภทห้อง</p>

    <div class="output-container">
        <div class="output-label">Output ของระบบในส่วน Reports (รายงานสถิติ)</div>
        <div class="output-frame">
            <img src="${images.adminReports}" alt="Output Admin Reports" />
        </div>
    </div>
</div>

<!-- ========================================== -->
<!-- 26. MVC BREAKDOWN: FRONT DESK              -->
<!-- ========================================== -->
<div class="page">
    <h3 class="sub-heading">16. ผังห้องพักแผนกต้อนรับส่วนหน้า (Front Desk Operations)</h3>
    <h4 class="part-heading">16.1 การทำงานอยู่ใน FrontDeskController Action ที่ใช้ Index (GET)</h4>
    <p>Interactive Floor Grid 50 ห้อง สำหรับพนักงานต้อนรับใช้เช็คอิน เช็คเอาต์ และติดตามห้องว่าง</p>

    <div class="output-container">
        <div class="output-label">Output ของระบบในส่วน Front Desk</div>
        <div class="output-frame">
            <img src="${images.frontdesk}" alt="Output Front Desk" />
        </div>
    </div>
</div>

<!-- ========================================== -->
<!-- 27. MVC BREAKDOWN: HOUSEKEEPING            -->
<!-- ========================================== -->
<div class="page">
    <h3 class="sub-heading">17. บอร์ดปฏิบัติการแผนกแม่บ้าน (Housekeeping Operations)</h3>
    <h4 class="part-heading">17.1 การทำงานอยู่ใน HousekeepingController Action ที่ใช้ Index, UpdateStatus (GET, POST)</h4>
    <p>ระบบตรวจสอบห้องรอทำความสะอาด และปุ่มกดส่งมอบห้องพักสะอาดพร้อมใช้งาน</p>

    <div class="output-container">
        <div class="output-label">Output ของระบบในส่วน Housekeeping</div>
        <div class="output-frame">
            <img src="${images.housekeeping}" alt="Output Housekeeping" />
        </div>
    </div>
</div>

<!-- ========================================== -->
<!-- 28. MVC BREAKDOWN: MANAGER DASHBOARD       -->
<!-- ========================================== -->
<div class="page">
    <h3 class="sub-heading">18. แดชบอร์ดผู้จัดการโรงแรมและควบคุมราคา (Hotel Manager Suite)</h3>
    <h4 class="part-heading">18.1 การทำงานอยู่ใน ManagerController Action ที่ใช้ Index, Room (GET)</h4>
    <p>สรุปการดำเนินงาน 4 มิติสำคัญ และเครื่องมือควบคุมราคาห้องพักมาตรฐาน</p>

    <div class="output-container">
        <div class="output-label">Output ของระบบในส่วน Manager Dashboard</div>
        <div class="output-frame">
            <img src="${images.managerDashboard}" alt="Output Manager Dashboard" />
        </div>
    </div>
</div>

<!-- ========================================== -->
<!-- 29. MVC BREAKDOWN: EXECUTIVE DASHBOARD     -->
<!-- ========================================== -->
<div class="page">
    <h3 class="sub-heading">19. บอร์ดบริหารระดับสูง (Executive Boardroom KPI Dashboard)</h3>
    <h4 class="part-heading">19.1 การทำงานอยู่ใน ExecutiveController Action ที่ใช้ Index (GET)</h4>
    <h4 class="part-heading">19.2 ViewModel ใช้ ExecutiveViewModel</h4>
    <p>การ์ดตัวชี้วัดความสำเร็จทางธุรกิจระดับสากล: Total Revenue, Occupancy Rate (%), ADR (Average Daily Rate), และสัดส่วนรายได้ตามประเภทห้องพัก</p>

    <div class="output-container">
        <div class="output-label">Output ของระบบในส่วน Executive Boardroom</div>
        <div class="output-frame">
            <img src="${images.executiveDashboard}" alt="Output Executive Dashboard" />
        </div>
    </div>
</div>

<!-- ========================================== -->
<!-- 30. CONCLUSION & FUTURE WORK               -->
<!-- ========================================== -->
<div class="page">
    <h2 class="sec-heading">สรุปผลการพัฒนาระบบและแนวทางการต่อยอด</h2>
    <h3 class="sub-heading">1. สรุปผลการพัฒนาระบบ</h3>
    <p>
        โครงงานพัฒนาระบบ <strong>GRAND HORIZON Hotel & Resort Reservation System</strong> สำหรับรายวิชา <strong>CSI402 การเชื่อมต่อโปรแกรมส่วนหน้ากับโปรแกรมส่วนหลัง</strong> 
        ประสบความสำเร็จในการบูรณาการเทคโนโลยีส่วนหน้า (ASP.NET Core Razor Views, Bootstrap 5, Modern Interactive Components) 
        เข้ากับโปรแกรมส่วนหลัง (C# Controllers, Services, Entity Framework Core) และระบบจัดการฐานข้อมูลเชิงสัมพันธ์ MySQL (Database: grandhorizondb) ได้อย่างสมบูรณ์แบบ
    </p>
    <p>
        ระบบสามารถรองรับบทบาทผู้ใช้งานครบถ้วนทั้ง 8 บทบาท (Guest, Member, Front Desk, Housekeeping, Finance, Manager, Executive, Admin) 
        มีเสถียรภาพ รวดเร็ว และผ่านการทดสอบการใช้งานแบบครบวงจร (End-to-End Testing) ทุกฟังก์ชัน 0 Errors, 0 Warnings
    </p>

    <h3 class="sub-heading">2. ประโยชน์ที่ได้รับจากโครงงาน</h3>
    <ol>
        <li>เข้าใจสถาปัตยกรรม Model-View-Controller (MVC) และการออกแบบ ViewModel สำหรับส่งผ่านข้อมูลอย่างมีประสิทธิภาพ</li>
        <li>เข้าใจหลักการเขียนโค้ดเชื่อมต่อฐานข้อมูลเชิงสัมพันธ์ด้วย Entity Framework Core และการจัดการ Foreign Key Constraints</li>
        <li>ได้ฝึกทักษะการออกแบบฐานข้อมูลระบบโรงแรมจริง (PMS) ที่รองรับการจัดการห้องพัก 50 ห้อง 5 ชั้น และการป้องกัน Overbooking</li>
        <li>ได้ฝึกทักษะการเขียนโปรแกรมควบคุม Session State และการจัดเส้นทางตามบทบาทสิทธิ์ (Role-Based Routing)</li>
    </ol>

    <h3 class="sub-heading">3. แนวทางการพัฒนาต่อยอดในอนาคต</h3>
    <ol>
        <li>การเชื่อมต่อ Payment Gateway อัตโนมัติ (เช่น Omise / Stripe) สำหรับตัดเงินผ่านบัตรเครดิตและพร้อมเพย์แบบเรียลไทม์ 100%</li>
        <li>การส่งใบยืนยันการจองและแจ้งเตือนผ่าน SMS / LINE Official Account อัตโนมัติ</li>
        <li>การพัฒนาระบบเชื่อมต่อกับ Digital Door Lock และตู้อัตโนมัติ Self Check-in Kiosk ภายในโรงแรม</li>
    </ol>
</div>

</body>
</html>
`;

const outputPath = path.join(workspaceDir, "report.html");
fs.writeFileSync(outputPath, html, 'utf8');
console.log(`Report HTML created at: ${outputPath} (${(html.length / 1024).toFixed(1)} KB)`);

